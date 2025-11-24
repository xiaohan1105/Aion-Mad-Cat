using System;

namespace Common.Brainiac.Base.FlexibleProperties
{
    public interface ICanUseDefinition
	{
		Type PropertyType { get; }
		string DefinitionName { get; set; }
		string DefinitionMember { get; set; }
	}
}
