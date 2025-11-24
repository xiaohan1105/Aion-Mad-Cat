using Common.Database;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Tasks.Cron;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.World.Services;
using System;
using System.Collections.Concurrent;
using System.Linq;

namespace GameWorldServer.Model.Borad.Services
{
    [Startup(StartupType.Other)]
    public sealed class BoardService : Singleton<BoardService>, IStartup
    {
        const int m_dailySec = 60 * 60 * 24;//1 daily in sec
        const int m_resetDay = 3;
        const int m_resetHour = 9;

        static int FreeDiceCount = 5;
        static int ResetCount = 25;

        CronTask m_resetTask;

        ConcurrentDictionary<uint, PlayerBoard> m_boards;

        public int ResetTimeSec => ((int)MathF.Abs((float)(m_resetDay - DateTime.Now.DayOfWeek - 1)) * m_dailySec) + ((24 - DateTime.Now.Hour + m_resetHour) * 60 * 60) + ((60 - DateTime.Now.Minute) * 60) + (60 - DateTime.Now.Second);
        public void Initialize()
        {
            var dbBoard = GameDbCollection.Instance.Boards.GetObjects().CastObjects<PlayerBoard>().ToDictionary(b => b.DBBoard.PlayerId);
            m_boards = new ConcurrentDictionary<uint, PlayerBoard>(dbBoard);
            m_resetTask = ThreadPoolManager.ScheduleCron($"Boards Resset Cron", () =>
            {
                foreach (var board in m_boards)
                {
                    BoardReset(board.Value);
                    board.Value.FreeDices = FreeDiceCount;
                    board.Value.ResetCount = ResetCount;
                    WorldService.Instance.GetPlayer(board.Key)?.PlayerController.OnUpdateBoard();
                }
                GameDbCollection.Instance.Boards.SaveObjects(m_boards.Select(b => b.Value.DBBoard));
            }, $"0 {m_resetHour} * * {m_resetDay}");
        }
        public PlayerBoard GetPlayerBoard(uint playerId)
        {
            if (!m_boards.ContainsKey(playerId))
            {
                PlayerBoard result;
                var tables = DataManager.Instance.BoardTemplates.Ids;
                var table = Utility.Random.Next(tables.Count());
                m_boards.TryAdd(playerId, result = new PlayerBoard(playerId, tables.ElementAt(table), 0, 0, 0, FreeDiceCount, ResetCount));
                return result;
            }
            else return m_boards[playerId];
        }
        public static void AddDice(PlayerObject player, int dice)
        {
            player.Board.Dices += dice;
            player.PlayerController.OnUpdateBoard();
        }
        public static void AddReset(PlayerObject player, int resetCount)
        {
            player.Board.ResetCount += resetCount;
            player.PlayerController.OnUpdateBoard();
        }
        public static void BoardManualReset(PlayerObject player)
        {
            var board = player.Board;
            board.ResetCount--;
            BoardReset(board);
            player.PlayerController.OnUpdateBoard();
        }
        public static void DropDice(PlayerObject player, bool freeDice)
        {
            if (player == null) return;

            var board = player.Board;

            if (freeDice)
            {
                if (board.FreeDices <= 0)
                    return;
                board.FreeDices--;
            }
            else
            {
                if (board.Dices <= 0)
                    return;
                board.Dices--;
            }

            int number = Utility.Random.Next(1, 7);
            long slot = 0;
            int roll = 0;
            for (int i = board.Position + 1; i <= 31; i++)
            {
                if (i == 31)
                {
                    i = 0;
                    continue;
                }
                slot = (board.BoradMask >> i) & 1;

                if (slot == 0 && ++roll >= number)
                {
                    board.Position = i;
                    break;
                }
            }
            board.BoradMask |= (1L << (board.Position % 31));

            player.PlayerController.OnUpdateBoard(number);

            if (board.Table.RewardItems.ContainsKey(board.Position) && board.Table.RewardItemNums.ContainsKey(board.Position))
            {
                ThreadPoolManager.Schedule($"Broad reward to {player}", () => ItemService.AddNewItem(player, board.Table.RewardItems[board.Position], board.Table.RewardItemNums[board.Position]), number * 1000 + 300);
            }
        }
        public static void BoardReset(PlayerBoard board)
        {
            var tables = DataManager.Instance.BoardTemplates.Ids;
            var table = Utility.Random.Next(tables.Count());

            board.TableId = tables.ElementAt(table);
            board.BoradMask = 0;
            board.Position = 0;
        }
    }
}
