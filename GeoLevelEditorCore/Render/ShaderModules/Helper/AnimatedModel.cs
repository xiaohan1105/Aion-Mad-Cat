using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace GeoLevelEditorCore.Render.ShaderModules.Helper
{
    /// <summary>
    /// An encloser for an XNA model that we will use that includes support for
    /// bones, animation, and some manipulations.
    /// </summary>
    public class AnimatedModel
    {
        #region Fields

        /// <summary>
        /// The actual underlying XNA model
        /// </summary>
        private Model model = null;


        private Matrix[] skeleton;

        private Matrix[] boneTransforms;

        /// <summary>
        /// The model asset name
        /// </summary>
        private string assetName = "";


        private bool hasSkinnedVertexType = false;
        private bool hasNormals = false;
        private bool hasTexCoords = false;

        #endregion

        #region Properties

        /// <summary>
        /// The actual underlying XNA model
        /// </summary>
        public Model Model
        {
            get { return model; }
        }


        #endregion

        #region Construction and Loading

        /// <summary>
        /// Constructor. Creates the model from an XNA model
        /// </summary>
        /// <param name="assetName">The name of the asset for this model</param>
        public AnimatedModel(string assetName)
        {
            this.assetName = assetName;

        }

        /// <summary>
        /// Load the model asset from content
        /// </summary>
        /// <param name="content"></param>
        public bool LoadContent(ContentManager content)
        {
            bool success = false;
            this.model = content.Load<Model>(assetName);
            
            
            VertexElement[] test = model.Meshes[0].MeshParts[0].VertexBuffer.VertexDeclaration.GetVertexElements();

            for (int index = 0; index < test.Length; index++)
            {
                var t = test[index];
                if (t.VertexElementUsage == VertexElementUsage.BlendWeight)
                {
                    hasSkinnedVertexType = true;
                }
                else if (t.VertexElementUsage == VertexElementUsage.Normal)
                {
                    hasNormals = true;
                }
                else if (t.VertexElementUsage == VertexElementUsage.TextureCoordinate)
                {
                    hasTexCoords = true;
                }
            }

            return success;
        }


        #endregion

        

       

        #region Updating

        /// <summary>
        /// Update animation for the model.
        /// </summary>
        /// <param name="gameTime"></param>
        public void Update(GameTime gameTime)
        {

        }

        #endregion

        #region Drawing

        /// <summary>
        /// Draw the model
        /// </summary>
        public void Draw(Matrix world, Matrix view, Matrix viewProjection, Vector3 cameraPosition, bool computeTransform)
        {
            if (model == null)
                return;


            //// Draw the model.
            foreach (ModelMesh modelMesh in model.Meshes)
            {
                foreach (Effect effect in modelMesh.Effects)
                {
                    if (effect is BasicEffect)
                    {
                        BasicEffect beffect = effect as BasicEffect;
                        beffect.World = boneTransforms[modelMesh.ParentBone.Index] * world;
                        beffect.View = view;
                        beffect.Projection = viewProjection;
                        beffect.EnableDefaultLighting();
                        beffect.PreferPerPixelLighting = true;
                    }

                    if (effect is SkinnedEffect)
                    {
                        SkinnedEffect seffect = effect as SkinnedEffect;
                        seffect.World = boneTransforms[modelMesh.ParentBone.Index] * world;
                        seffect.View = view;
                        seffect.Projection = viewProjection;
                        seffect.EnableDefaultLighting();
                        seffect.PreferPerPixelLighting = true;
                        seffect.SetBoneTransforms(skeleton);
                    }
                }

                modelMesh.Draw();
            }
        }


        #endregion

    }
}
