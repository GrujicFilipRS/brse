namespace BRSE.Core.Structures;

public struct Matrix4x4
{
    public float M11;
    public float M12;
    public float M13;
    public float M14;
    public float M21;
    public float M22;
    public float M23;
    public float M24;
    public float M31;
    public float M32;
    public float M33;
    public float M34;
    public float M41;
    public float M42;
    public float M43;
    public float M44;

    public Matrix4x4(
        float m11, float m12, float m13, float m14,
        float m21, float m22, float m23, float m24,
        float m31, float m32, float m33, float m34,
        float m41, float m42, float m43, float m44)
    {
        M11 = m11;
        M12 = m12;
        M13 = m13;
        M14 = m14;
        M21 = m21;
        M22 = m22;
        M23 = m23;
        M24 = m24;
        M31 = m31;
        M32 = m32;
        M33 = m33;
        M34 = m34;
        M41 = m41;
        M42 = m42;
        M43 = m43;
        M44 = m44;
    }

    public override string ToString()
    {
        return $"Matrix4x4({M11}, {M12}, {M13}, {M14}, {M21}, {M22}, {M23}, {M24}, {M31}, {M32}, {M33}, {M34}, {M41}, {M42}, {M43}, {M44})";
    }

    public static Matrix4x4 Identity => new(
        1f, 0f, 0f, 0f,
        0f, 1f, 0f, 0f,
        0f, 0f, 1f, 0f,
        0f, 0f, 0f, 1f);

    public static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)
    {
        return new Matrix4x4(
            a.M11 * b.M11 + a.M12 * b.M21 + a.M13 * b.M31 + a.M14 * b.M41,
            a.M11 * b.M12 + a.M12 * b.M22 + a.M13 * b.M32 + a.M14 * b.M42,
            a.M11 * b.M13 + a.M12 * b.M23 + a.M13 * b.M33 + a.M14 * b.M43,
            a.M11 * b.M14 + a.M12 * b.M24 + a.M13 * b.M34 + a.M14 * b.M44,
            a.M21 * b.M11 + a.M22 * b.M21 + a.M23 * b.M31 + a.M24 * b.M41,
            a.M21 * b.M12 + a.M22 * b.M22 + a.M23 * b.M32 + a.M24 * b.M42,
            a.M21 * b.M13 + a.M22 * b.M23 + a.M23 * b.M33 + a.M24 * b.M43,
            a.M21 * b.M14 + a.M22 * b.M24 + a.M23 * b.M34 + a.M24 * b.M44,
            a.M31 * b.M11 + a.M32 * b.M21 + a.M33 * b.M31 + a.M34 * b.M41,
            a.M31 * b.M12 + a.M32 * b.M22 + a.M33 * b.M32 + a.M34 * b.M42,
            a.M31 * b.M13 + a.M32 * b.M23 + a.M33 * b.M33 + a.M34 * b.M43,
            a.M31 * b.M14 + a.M32 * b.M24 + a.M33 * b.M34 + a.M34 * b.M44,
            a.M41 * b.M11 + a.M42 * b.M21 + a.M43 * b.M31 + a.M44 * b.M41,
            a.M41 * b.M12 + a.M42 * b.M22 + a.M43 * b.M32 + a.M44 * b.M42,
            a.M41 * b.M13 + a.M42 * b.M23 + a.M43 * b.M33 + a.M44 * b.M43,
            a.M41 * b.M14 + a.M42 * b.M24 + a.M43 * b.M34 + a.M44 * b.M44);
    }

    public static Vector4 operator *(Matrix4x4 matrix, Vector4 vector)
    {
        return new Vector4(
            matrix.M11 * vector.X + matrix.M12 * vector.Y + matrix.M13 * vector.Z + matrix.M14 * vector.W,
            matrix.M21 * vector.X + matrix.M22 * vector.Y + matrix.M23 * vector.Z + matrix.M24 * vector.W,
            matrix.M31 * vector.X + matrix.M32 * vector.Y + matrix.M33 * vector.Z + matrix.M34 * vector.W,
            matrix.M41 * vector.X + matrix.M42 * vector.Y + matrix.M43 * vector.Z + matrix.M44 * vector.W);
    }

    public static Vector4 operator *(Vector4 vector, Matrix4x4 matrix)
    {
        return new Vector4(
            vector.X * matrix.M11 + vector.Y * matrix.M21 + vector.Z * matrix.M31 + vector.W * matrix.M41,
            vector.X * matrix.M12 + vector.Y * matrix.M22 + vector.Z * matrix.M32 + vector.W * matrix.M42,
            vector.X * matrix.M13 + vector.Y * matrix.M23 + vector.Z * matrix.M33 + vector.W * matrix.M43,
            vector.X * matrix.M14 + vector.Y * matrix.M24 + vector.Z * matrix.M34 + vector.W * matrix.M44);
    }

    public static Matrix4x4 Multiply(Matrix4x4 a, Matrix4x4 b)
    {
        return a * b;
    }

    public Matrix4x4 Multiply(Matrix4x4 other)
    {
        return this * other;
    }

    public Vector4 Multiply(Vector4 vector)
    {
        return this * vector;
    }

    public static Vector4 Multiply(Matrix4x4 matrix, Vector4 vector)
    {
        return matrix * vector;
    }

    public Matrix4x4 Transpose()
    {
        return new Matrix4x4(
            M11, M21, M31, M41,
            M12, M22, M32, M42,
            M13, M23, M33, M43,
            M14, M24, M34, M44);
    }

    public Matrix4x4 Transposed()
    {
        return Transpose();
    }

    private float[,] ToArray()
    {
        return new float[,]
        {
            { M11, M12, M13, M14 },
            { M21, M22, M23, M24 },
            { M31, M32, M33, M34 },
            { M41, M42, M43, M44 }
        };
    }

    private static Matrix4x4 FromArray(float[,] values)
    {
        return new Matrix4x4(
            values[0, 0], values[0, 1], values[0, 2], values[0, 3],
            values[1, 0], values[1, 1], values[1, 2], values[1, 3],
            values[2, 0], values[2, 1], values[2, 2], values[2, 3],
            values[3, 0], values[3, 1], values[3, 2], values[3, 3]);
    }

    public float Determinant()
    {
        float[,] a = ToArray();
        float determinant = 0f;

        for (int column = 0; column < 4; column++)
        {
            float[,] minor = new float[3, 3];
            for (int row = 1; row < 4; row++)
            {
                int minorColumn = 0;
                for (int sourceColumn = 0; sourceColumn < 4; sourceColumn++)
                {
                    if (sourceColumn == column)
                    {
                        continue;
                    }

                    minor[row - 1, minorColumn++] = a[row, sourceColumn];
                }
            }

            float cofactor =
                minor[0, 0] * (minor[1, 1] * minor[2, 2] - minor[1, 2] * minor[2, 1])
                - minor[0, 1] * (minor[1, 0] * minor[2, 2] - minor[1, 2] * minor[2, 0])
                + minor[0, 2] * (minor[1, 0] * minor[2, 1] - minor[1, 1] * minor[2, 0]);
            determinant += (column % 2 == 0 ? 1f : -1f) * a[0, column] * cofactor;
        }

        return determinant;
    }

    public Matrix4x4 Inverse()
    {
        float[,] augmented = new float[4, 8];
        float[,] source = ToArray();

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                augmented[row, column] = source[row, column];
            }
            augmented[row, row + 4] = 1f;
        }

        for (int column = 0; column < 4; column++)
        {
            int pivotRow = column;
            float pivotMagnitude = MathF.Abs(augmented[column, column]);
            for (int row = column + 1; row < 4; row++)
            {
                float candidateMagnitude = MathF.Abs(augmented[row, column]);
                if (candidateMagnitude > pivotMagnitude)
                {
                    pivotMagnitude = candidateMagnitude;
                    pivotRow = row;
                }
            }

            if (pivotMagnitude < 1e-6f)
            {
                throw new InvalidOperationException("Matrix is singular and cannot be inverted.");
            }

            if (pivotRow != column)
            {
                for (int item = 0; item < 8; item++)
                {
                    (augmented[column, item], augmented[pivotRow, item]) =
                        (augmented[pivotRow, item], augmented[column, item]);
                }
            }

            float pivot = augmented[column, column];
            for (int item = 0; item < 8; item++)
            {
                augmented[column, item] /= pivot;
            }

            for (int row = 0; row < 4; row++)
            {
                if (row == column)
                {
                    continue;
                }

                float factor = augmented[row, column];
                for (int item = 0; item < 8; item++)
                {
                    augmented[row, item] -= factor * augmented[column, item];
                }
            }
        }

        float[,] inverse = new float[4, 4];
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                inverse[row, column] = augmented[row, column + 4];
            }
        }

        return FromArray(inverse);
    }
}