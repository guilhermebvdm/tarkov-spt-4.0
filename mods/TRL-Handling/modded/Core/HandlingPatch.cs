using SPT.Reflection.Patching;

namespace TarkovRedLine.Handling.Core;

/// <summary>
/// PA-01-07: o ModulePatch do SPT usa como ID do Harmony o nome curto da classe, e Disable() remove todos os
/// patches do alvo com esse ID. Prefixar com o GUID evita remover patch de outro mod com classe de mesmo nome.
/// </summary>
internal abstract class HandlingPatch : ModulePatch
{
    protected HandlingPatch(string name) : base("com.trl.handling." + name) { }
}
