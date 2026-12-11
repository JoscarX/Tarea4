namespace ProductManagement.Tests.Helpers;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class ScenarioCaseAttribute(string id, string story, string description, string expected) : Attribute
{
    public Scenario Describe(string methodName) =>
        new(id, story, "Funcional", description, expected,
            $"Verificado mediante las aserciones del caso. {expected}", $"{id}_{methodName}.png");
}
