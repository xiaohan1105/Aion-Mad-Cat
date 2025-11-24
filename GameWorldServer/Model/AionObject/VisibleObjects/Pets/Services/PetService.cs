using Common.Models.Colors;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates;
using GameWorldServer.Model.World.Services;
using GameWorldServer.Tasks.Manager;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Services
{
    public sealed class PetService
    {
        public static void Addopt(PlayerObject player, uint eggObjId, string name, int decoration, ColorRGB color)
        {
            var item = player.Inventory.GetItem(eggObjId);
            if (item == null) return;

            var template = DataManager.Instance.PetTemplates[item.Template.FuncPetName];

            if (item.Template.FuncPetDurMinute > 0)
                AddPet(player, template, name, decoration, color, DateTime.Now.AddMinutes(item.Template.FuncPetDurMinute));
            else
                AddPet(player, template, name, decoration, color, null);
        }
        public static void SpawnPet(PlayerObject master, int petId)
        {//TODO Tasks and calculation (mood, hungry etc.)
            if (master.FamiliarList.ActiveFailiar != null)
                FamiliarService.DismissFamiliar(master);

            master.PetList.ActivePet = SpawnService.SpawnPet(master, master.PetList[petId]);
        }
        public static void DespawnPet(PlayerObject master, int petId, bool isManualDespawn = false)
        {
            var pet = master.PetList[petId];

            pet?.Controller.Delete();

            master.PetList.ActivePet = null;
        }
        public static void SurrenderPet(PlayerObject master, int petId)
        {
            //TODO SurrenderPet
            master.PetList.Remove(petId);
        }
        public static void AddDopingItem(PlayerObject master, int dopingItemId, int dopingSlot)
        {
            var pet = master.PetList.ActivePet;
            if (pet == null) return;//TODO Message

            var item = DataManager.Instance.ItemTemplates[dopingItemId];

            if (item == null || !item.DopingPetUseable) return;//TODO Message

            pet.PetController.AddDopingItem(dopingItemId, dopingSlot);
        }
        public static void RemoveDopingItem(PlayerObject master, int dopingItemId, int dopingSlot)
        {
            var pet = master.PetList.ActivePet;
            if (pet == null) return;//TODO Message

            pet.PetController.RemoveDopingItem(dopingSlot);
        }
        public static void MoveDopingItem(PlayerObject master, int dopingSlot1, int dopingSlot2)
        {
            var pet = master.PetList.ActivePet;
            if (pet == null) return;//TODO Message

            pet.PetController.MoveDopingItem(dopingSlot1, dopingSlot2);
        }
        public static void UseDopingItem(PlayerObject player, int dopingItemId, int dopingSlot1)
        {
            var pet = player.PetList.ActivePet;
            if (pet == null) return;
            var item = player.Inventory.GetItem(dopingItemId);
            var useEnv = new ItemUseEnv(player, item, item.Template.ItemAction);
            var task = ThreadPoolManager.Schedule($"Doping pet: {pet.ModelId} player: {player.Name} itemId: {dopingItemId}", () => useEnv.UseItemWithPet(), 0, useEnv.CastingDelay);//TODO Test buff
            pet.Controller.AddTask(TaskId.Doping, task);
        }
        public static void RenamePet(PlayerObject master, int petId, string petName)
        {
            var pet = master.PetList.ActivePet;
            if (pet == null || pet.ModelId != petId) return;//TODO Message

            pet.PetController.ChangeName(petName);
        }
        public static void LootingPet(PlayerObject master, bool looting)
        {
            var pet = master.PetList.ActivePet;
            if (pet == null || pet.PetTemplate.FuncType1 != PetFunctionType.Looting || pet.PetTemplate.FuncType2 != PetFunctionType.Looting) return;//TODO Message

            pet.PetController.OnLooting(looting);
        }
        static void AddPet(PlayerObject player, PetTemplate template, string name, int decoration, ColorRGB color, DateTime? expireTime)
        {
            var pet = PetFactory.CreatePet(player, template.Id, name, decoration, color, expireTime);

            if (expireTime != null)
                ExpirableTaskManager.Instance.Add(pet, player);

            player.PetList.Add(pet);
        }
    }
}
