using Common.Models;
using GameWorldServer.Model.Recipes.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("combine_recipes")]
    public class CombineRecipes : ITemplateFile<CombineRecipeTemplate>
    {
        [XmlElement(ElementName = "combine_recipe")]
        public List<CombineRecipeTemplate> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
