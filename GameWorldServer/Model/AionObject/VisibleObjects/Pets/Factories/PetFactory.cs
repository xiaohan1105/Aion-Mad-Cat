using Common.Models.Colors;
using GameWorldServer.Data;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using MathCore;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Factories
{
    public sealed class PetFactory
    {
        public static PetObject CreatePet(PlayerObject master, int petId, string name, int decoration, ColorRGB color, DateTime? expireTime)
        {
            var template = DataManager.Instance.PetTemplates[petId];
            if (template == null) return null;
            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);

            var newPet = new PetObject(objectId, template, master, name, decoration, color, expireTime);
            newPet.Controller.SetOwner(newPet);

            return newPet;
        }
    }
}
