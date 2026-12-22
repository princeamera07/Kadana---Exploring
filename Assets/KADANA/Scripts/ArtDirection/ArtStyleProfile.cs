using UnityEngine;
using UnityEngine.Rendering;

namespace Kadana {
[CreateAssetMenu(menuName="Kadana/Art profile")]
public class ArtStyleProfile : ScriptableObject {
    [Tooltip("Source style for a texture variant. Originals leave this empty.")]
    public ArtStyleProfile parentStyle;
    public Material[] surfaces;
    public Material sky,trail,print;
    public Material[] marks;
    public VolumeProfile grade;
    public Color sun,ambient,haze,accent,ink;
    public float power=1.4f,density=.013f,outline;
    public LightShadows shadows=LightShadows.Soft;
    public FilterMode filtering;
    public Mesh ornament,fragment;
    public float scatter=1;
}
public enum Paint { Cement, Asphalt, Trim, Glass, Signal, Flesh, Shell, Eye, Steel, Grip, Blood, Flash, Leaf, Bark, Poster, Count }
}
