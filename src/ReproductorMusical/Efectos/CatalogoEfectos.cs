using System.Collections.Generic;

namespace ReproductorMusical.Efectos
{
    /// <summary>Lista de efectos del selector. B y C agregan aquí una línea por efecto.</summary>
    public static class CatalogoEfectos
    {
        public static List<IEfectoVisual> Crear() => new List<IEfectoVisual>
        {
            new EfectoFormaOnda(),
            // Persona B: new EfectoEspectroBarras(), new EfectoGeometrico(), ...
            // Persona C: new EfectoBezier(), new EfectoWireframe3D(), ...
        };
    }
}
