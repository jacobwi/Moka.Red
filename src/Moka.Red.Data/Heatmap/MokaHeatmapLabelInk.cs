namespace Moka.Red.Data.Heatmap;

/// <summary>The color a grid cell's label is written in. See <see cref="MokaHeatmap.LabelInk" />.</summary>
public enum MokaHeatmapLabelInk
{
	/// <summary>
	///     Black or white, whichever reads better on the color the cell shows, worked out by the browser. Where it can't
	///     work colors out, the theme's text on a halo of the surface. The default.
	/// </summary>
	Auto,

	/// <summary>The theme's text color on a halo of the surface, which reads on any cell.</summary>
	Halo,

	/// <summary>White, for a ramp that is dark at every step.</summary>
	Light,

	/// <summary>Black, for a ramp that is light at every step.</summary>
	Dark
}
