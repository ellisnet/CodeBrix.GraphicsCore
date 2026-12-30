namespace CodeBrix.GraphicsCore.Graphics3D;

/// <summary>The source language of a <see cref="GpuShader" />.</summary>
public enum ShaderLanguage
{
    /// <summary>WGSL (<see cref="GraphicsContext.CreateShader(string, string)" />).</summary>
    Wgsl = 0,

    /// <summary>SPIR-V words (<see cref="GraphicsContext.CreateShaderFromSpirV" />). They are refused, so no shader has this language.</summary>
    SpirV,

    /// <summary>SPIR-V words for the driver (<see cref="GraphicsContext.CreateShaderFromSpirVPassthrough" />). They are refused like <see cref="SpirV" />.</summary>
    SpirVPassthrough,

    /// <summary>A module another library created (<see cref="GraphicsContext.WrapShader" />).</summary>
    Unknown,
}
