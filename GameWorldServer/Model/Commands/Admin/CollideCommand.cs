using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Commands.Attributes;
using GameWorldServer.Model.Commands.Enums;
using GameWorldServer.Model.World.Services;
using MathCore;
using MathCore.Bounding.Collison;

namespace GameWorldServer.Model.Commands.Admin
{
    [CommandName(CommandType.Admin, "collide")]
    public sealed class CollideCommand
    {
        public static void RunCommand(PlayerObject admin, string[] parameters)
        {
            if (admin.Target == null)
            {
                admin.SendMessage("Must select a target!");
                return;
            }
            if (parameters.Length > 1 || parameters.Length == 1 && "me" != parameters[0])
            {
                return;
            }

            float x = admin.Target.WorldPosition.X;
            float y = admin.Target.WorldPosition.Y;
            float z = admin.Target.WorldPosition.Z;
            Vector3F target = new Vector3F(admin.WorldPosition.Position);

            if (parameters.Length == 1)
            {
                target.X = x;
                target.Y = y;
                target.Z = z;
            }

            if (parameters.Length == 1)
            {
                admin.SendMessage("From target direction:");
            }
            admin.SendMessage("Target: X=" + x + "; Y=" + y + "; Z=" + z);

            CollisionResults results = WorldService.Instance.Collisions(admin, target, 0f, true, false, CollisionIntention.All);
            CollisionResult closest = results.ClosestCollision;

            if (results.Count == 0)
            {
                admin.SendMessage("Hm... Nothing collidable?");
                if (parameters.Length == 0)
                {
                    return;
                }
                else
                {
                    closest = null;
                }
            }
            else
            {
                int count = 0;
                int closestId = 0;
                string description = "";
                foreach (var result in results.Results)
                {
                    count++;
                    if (result == closest)
                    {
                        closestId = count;
                    }
                    if (result.GeometryMesh == null)
                    {
                        description += count + ". " + result.ContactPoint + "\n";
                    }
                    else
                    {
                        //if (result.GeometryMesh.Name == null)
                        //{
                        //    description += count + ". " + result.ContactPoint + "; parent=" + result.GeometryMesh.Name + "\n";
                        //}
                        //else
                        //{
                        //    description += count + ". " + result.ContactPoint + "; name=" + result.GeometryMesh.Name + "\n";
                        //}
                    }
                }
                description += "-----------------------\nClosest: " + closestId + ". Distance: " + closest.Distance;
                admin.SendMessage(description);
            }

            CollisionResult closestOpposite = null;

            if (parameters.Length == 1)
            {
                admin.SendMessage("From opposite direction:");
                admin.SendMessage("Admin: X=" + admin.WorldPosition.X + "; Y=" + admin.WorldPosition.Y + "; Z=" + admin.WorldPosition.Z);

                results = WorldService.Instance.Collisions(admin, target, 0, true, false, CollisionIntention.All);
                closestOpposite = results.ClosestCollision;

                if (results.Count == 0)
                {
                    admin.SendMessage("Hm... Nothing collidable?");
                    closestOpposite = null;
                }
                else
                {
                    int count = 0;
                    int closestId = 0;
                    string description = "";
                    foreach (var result in results.Results)
                    {
                        count++;
                        if (result == closestOpposite)
                        {
                            closestId = count;
                        }
                        if (result.GeometryMesh == null)
                        {
                            description += count + ". " + result.ContactPoint + "\n";
                        }
                        else
                        {
                            //if (result.GeometryMesh.Name == null)
                            //{
                            //    description += count + ". " + result.ContactPoint + "; parent=" + result.GeometryMesh.Name + "\n";
                            //}
                            //else
                            //{
                            //    description += count + ". " + result.ContactPoint + "; name=" + result.GeometryMesh.Name + "\n";
                            //}
                        }
                    }
                    description += "-----------------------\nClosest: " + closestId + ". Distance: " + closestOpposite.Distance;
                    admin.SendMessage(description);
                }
            }

            if (parameters.Length == 0 && closest.ContactPoint.Z + 0.5f < admin.Target.WorldPosition.Z)
            {
                admin.SendMessage("Below actual Z!");
            }
            else
            {
                if (closest != null)
                {
                    //Npc npc = new Npc((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players), 200000, new NpcController(), WorldService.Instance.CreatePosition(admin.Position.WorldId, new Vector3F(closest.ContactPoint.X, closest.ContactPoint.Y, closest.ContactPoint.Z), 0, admin.Position.InstanceId));
                    //WorldService.Instance.Spawn(npc);
                }
                if (closestOpposite != null)
                {
                    //Npc npc = new Npc((uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players), 200000, new NpcController(), WorldService.Instance.CreatePosition(admin.Position.WorldId, new Vector3F(closestOpposite.ContactPoint.X, closestOpposite.ContactPoint.Y, closestOpposite.ContactPoint.Z), 0, admin.Position.InstanceId));
                    //WorldService.Instance.Spawn(npc);
                }
            }
        }
    }
}
