using System;
using System.Drawing;

namespace ReproductorMusical.Graficos
{
    /// <summary>Matriz homogenea 3x3 para transformaciones 2D.</summary>
    public sealed class Matriz3x3
    {
        private readonly double[,] _m;

        private Matriz3x3(double[,] valores) => _m = valores;

        public static Matriz3x3 Identidad() => new Matriz3x3(new[,]
        {
            { 1.0, 0.0, 0.0 },
            { 0.0, 1.0, 0.0 },
            { 0.0, 0.0, 1.0 }
        });

        public static Matriz3x3 Traslacion(double x, double y) => new Matriz3x3(new[,]
        {
            { 1.0, 0.0, x },
            { 0.0, 1.0, y },
            { 0.0, 0.0, 1.0 }
        });

        public static Matriz3x3 Escala(double x, double y) => new Matriz3x3(new[,]
        {
            { x, 0.0, 0.0 },
            { 0.0, y, 0.0 },
            { 0.0, 0.0, 1.0 }
        });

        public static Matriz3x3 Rotacion(double radianes)
        {
            double cos = Math.Cos(radianes);
            double sin = Math.Sin(radianes);
            return new Matriz3x3(new[,]
            {
                { cos, -sin, 0.0 },
                { sin, cos, 0.0 },
                { 0.0, 0.0, 1.0 }
            });
        }

        public static Matriz3x3 operator *(Matriz3x3 a, Matriz3x3 b)
        {
            var resultado = new double[3, 3];
            for (int fila = 0; fila < 3; fila++)
                for (int columna = 0; columna < 3; columna++)
                    for (int k = 0; k < 3; k++)
                        resultado[fila, columna] += a._m[fila, k] * b._m[k, columna];
            return new Matriz3x3(resultado);
        }

        public PointF Transformar(PointF punto)
        {
            double x = _m[0, 0] * punto.X + _m[0, 1] * punto.Y + _m[0, 2];
            double y = _m[1, 0] * punto.X + _m[1, 1] * punto.Y + _m[1, 2];
            double w = _m[2, 0] * punto.X + _m[2, 1] * punto.Y + _m[2, 2];
            if (Math.Abs(w) < 1e-12) return new PointF((float)x, (float)y);
            return new PointF((float)(x / w), (float)(y / w));
        }
    }

    public static class Transformaciones2D
    {
        public static PointF Trasladar(PointF punto, float x, float y)
            => Matriz3x3.Traslacion(x, y).Transformar(punto);

        public static PointF Rotar(PointF punto, double radianes)
            => Matriz3x3.Rotacion(radianes).Transformar(punto);

        public static PointF Escalar(PointF punto, float x, float y)
            => Matriz3x3.Escala(x, y).Transformar(punto);

        public static PointF Aplicar(PointF punto, Matriz3x3 transformacion)
        {
            if (transformacion == null) throw new ArgumentNullException(nameof(transformacion));
            return transformacion.Transformar(punto);
        }
    }

    /// <summary>Punto 3D usado por el modelo wireframe.</summary>
    public readonly struct Punto3D
    {
        public Punto3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }
        public double Y { get; }
        public double Z { get; }
    }

    /// <summary>Matriz homogenea 4x4 para transformaciones 3D.</summary>
    public sealed class Matriz4x4
    {
        private readonly double[,] _m;

        private Matriz4x4(double[,] valores) => _m = valores;

        public static Matriz4x4 Identidad() => new Matriz4x4(new[,]
        {
            { 1.0, 0.0, 0.0, 0.0 },
            { 0.0, 1.0, 0.0, 0.0 },
            { 0.0, 0.0, 1.0, 0.0 },
            { 0.0, 0.0, 0.0, 1.0 }
        });

        public static Matriz4x4 Traslacion(double x, double y, double z) => new Matriz4x4(new[,]
        {
            { 1.0, 0.0, 0.0, x },
            { 0.0, 1.0, 0.0, y },
            { 0.0, 0.0, 1.0, z },
            { 0.0, 0.0, 0.0, 1.0 }
        });

        public static Matriz4x4 Escala(double x, double y, double z) => new Matriz4x4(new[,]
        {
            { x, 0.0, 0.0, 0.0 },
            { 0.0, y, 0.0, 0.0 },
            { 0.0, 0.0, z, 0.0 },
            { 0.0, 0.0, 0.0, 1.0 }
        });

        public static Matriz4x4 RotacionX(double radianes)
        {
            double cos = Math.Cos(radianes);
            double sin = Math.Sin(radianes);
            return new Matriz4x4(new[,]
            {
                { 1.0, 0.0, 0.0, 0.0 },
                { 0.0, cos, -sin, 0.0 },
                { 0.0, sin, cos, 0.0 },
                { 0.0, 0.0, 0.0, 1.0 }
            });
        }

        public static Matriz4x4 RotacionY(double radianes)
        {
            double cos = Math.Cos(radianes);
            double sin = Math.Sin(radianes);
            return new Matriz4x4(new[,]
            {
                { cos, 0.0, sin, 0.0 },
                { 0.0, 1.0, 0.0, 0.0 },
                { -sin, 0.0, cos, 0.0 },
                { 0.0, 0.0, 0.0, 1.0 }
            });
        }

        public static Matriz4x4 RotacionZ(double radianes)
        {
            double cos = Math.Cos(radianes);
            double sin = Math.Sin(radianes);
            return new Matriz4x4(new[,]
            {
                { cos, -sin, 0.0, 0.0 },
                { sin, cos, 0.0, 0.0 },
                { 0.0, 0.0, 1.0, 0.0 },
                { 0.0, 0.0, 0.0, 1.0 }
            });
        }

        public static Matriz4x4 operator *(Matriz4x4 a, Matriz4x4 b)
        {
            var resultado = new double[4, 4];
            for (int fila = 0; fila < 4; fila++)
                for (int columna = 0; columna < 4; columna++)
                    for (int k = 0; k < 4; k++)
                        resultado[fila, columna] += a._m[fila, k] * b._m[k, columna];
            return new Matriz4x4(resultado);
        }

        public Punto3D Transformar(Punto3D punto)
        {
            double x = _m[0, 0] * punto.X + _m[0, 1] * punto.Y + _m[0, 2] * punto.Z + _m[0, 3];
            double y = _m[1, 0] * punto.X + _m[1, 1] * punto.Y + _m[1, 2] * punto.Z + _m[1, 3];
            double z = _m[2, 0] * punto.X + _m[2, 1] * punto.Y + _m[2, 2] * punto.Z + _m[2, 3];
            double w = _m[3, 0] * punto.X + _m[3, 1] * punto.Y + _m[3, 2] * punto.Z + _m[3, 3];
            if (Math.Abs(w) > 1e-12 && Math.Abs(w - 1) > 1e-12)
                return new Punto3D(x / w, y / w, z / w);
            return new Punto3D(x, y, z);
        }
    }

    public static class ProyeccionPerspectiva
    {
        public static bool Proyectar(
            Punto3D punto, float centroX, float centroY, float distanciaFocal, out PointF pantalla)
        {
            double denominador = distanciaFocal + punto.Z;
            if (denominador <= 1) { pantalla = PointF.Empty; return false; }

            float escala = (float)(distanciaFocal / denominador);
            pantalla = new PointF(
                centroX + (float)punto.X * escala,
                centroY - (float)punto.Y * escala);
            return true;
        }
    }
}
