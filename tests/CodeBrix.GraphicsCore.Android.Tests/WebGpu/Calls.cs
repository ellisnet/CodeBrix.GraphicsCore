using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;

namespace CodeBrix.GraphicsCore.Android.Tests;

/// <summary>Reads from a compiled method what it calls.</summary>
internal static class Calls
{
    private static readonly Dictionary<int, OpCode> Instructions = typeof(OpCodes).GetFields(BindingFlags.Public | BindingFlags.Static).Select(field => (OpCode)field.GetValue(null)).ToDictionary(code => (int)(ushort)code.Value);

    // The methods a method's instructions call. Looks for the call instructions byte by byte, so it can find something
    // that is no call in other data, but never misses one.
    public static IEnumerable<MethodBase> Of(MethodInfo method)
    {
        byte[] body = method.GetMethodBody()?.GetILAsByteArray() ?? Array.Empty<byte>();
        for (int index = 0; index + 4 < body.Length; index++)
        {
            if (body[index] != OpCodes.Call.Value && body[index] != OpCodes.Callvirt.Value) continue;
            MethodBase callee = null;
            try
            {
                callee = method.Module.ResolveMethod(BitConverter.ToInt32(body, index + 1));
            }
            catch (ArgumentException)
            {
                // Not a call after all.
            }

            if (callee != null) yield return callee;
        }
    }

    /// <summary>Whether a method decides anything: a condition, a loop or a switch.</summary>
    /// <param name="method">The method.</param>
    /// <returns>True when one of its instructions is a conditional branch.</returns>
    public static bool Decides(MethodInfo method)
    {
        byte[] body = method.GetMethodBody().GetILAsByteArray();
        for (int index = 0; index < body.Length;)
        {
            OpCode code = Instructions[body[index] == 0xFE ? 0xFE00 | body[index + 1] : body[index]];
            if (code.FlowControl == FlowControl.Cond_Branch) return true;
            index += code.Size + code.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                _ => 4,
            };
        }

        return false;
    }
}
