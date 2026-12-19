namespace CodeBrix.GraphicsCore.Graphics3D;

/// <summary>The source language of a <see cref="GpuShader" />.</summary>
public enum ShaderLanguage
{
    /// <summary>WGSL (<see cref="GraphicsContext.CreateShader(string, string)" />).</summary>
    Wgsl = 0,

    /// <summary>SPIR-V words (<see cref="GraphicsContext.CreateShaderFromSpirV" />), validated and translated by the engine.</summary>
    SpirV,

    /// <summary>SPIR-V given to the engine's passthrough entry point (<see cref="GraphicsContext.CreateShaderFromSpirVPassthrough" />; validated and translated like <see cref="SpirV" /> on the current engine).</summary>
    SpirVPassthrough,

    /// <summary>A module another library created (<see cref="GraphicsContext.WrapShader" />).</summary>
    Unknown,
}
