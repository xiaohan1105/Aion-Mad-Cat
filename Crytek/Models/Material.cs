using System;
using System.Collections.Generic;
using System.IO;

namespace Crytek.Models
{
    public class Material
    {
        public int ID { get; set; }
        /// <summary>
        /// Type of Material associated with this name
        /// </summary>
        public MtlType MatType { get; internal set; }
        /// <summary>
        /// Name of the Material
        /// </summary>
        public string Name { get; set; }
        public IRGB DiffuseColor;
        public IRGB SpecularColor;
        public IRGB AmbientColor;

        public float SpecLevel;
        public float SpecShininess = 0.1f;
        public float SelfIllum;
        public float Opacity;

        public TextureMap[] TextureMaps = new TextureMap[10];

        public List<MtlFlag> Flags;

        public float DynBounce;
        public float DynStaticFriction;
        public float DynSlidingFriction;
        public static Material Read(BinaryReader b)
        {
            Material result = new Material
            {
                Name = b.ReadFString(128),
                MatType = (MtlType)b.ReadUInt32()
            };
            if(result.MatType == MtlType.STANDARD)
            {
                result.DiffuseColor = IRGB.Read(b);
                result.SpecularColor = IRGB.Read(b);
                result.AmbientColor = IRGB.Read(b);

                b.BaseStream.Position += 3;

                result.SpecLevel = b.ReadSingle();
                result.SpecShininess = b.ReadSingle();
                result.SelfIllum = b.ReadSingle();
                result.Opacity = b.ReadSingle();

                b.BaseStream.Position += 8;

                for (int i = 0; i < 10; i++)
                {
                    result.TextureMaps[i] = TextureMap.Read(b);
                }

                result.Flags = new List<MtlFlag>();
                uint flags = b.ReadUInt32();
                foreach (MtlFlag flag in Enum.GetValues(typeof(MtlFlag)))
                {
                    if ((((int)flag) & flags) == ((int)flag))
                    {
                        result.Flags.Add(flag);
                    }
                }
                result.DynBounce = b.ReadSingle();
                result.DynStaticFriction = b.ReadSingle();
                result.DynSlidingFriction = b.ReadSingle();
            }

            return result;
        }
    }
}
