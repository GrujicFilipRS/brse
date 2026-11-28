using BRSE.Core.Structures;

namespace BRSE.Numerics.ComplexNumerics;

public static class ComplexRootFinder
{
    public static ComplexRootResult NewtonRaphson(
        Func<Complex, Complex> function,
        Func<Complex, Complex> derivative,
        Complex initialGuess,
        double tolerance = 1e-10d,
        int maxIterations = 100
    )
    {
        Complex currentGuess = initialGuess;
        int iterations = 0;
        bool converged = false;

        while (iterations < maxIterations)
        {
            Complex functionValue = function(currentGuess);
            Complex derivativeValue = derivative(currentGuess);

            if (derivativeValue.IsZero)
                break;
            
            Complex nextGuess = currentGuess - ComplexArithmetic.Divide(functionValue, derivativeValue);

            if (ComplexArithmetic.StableMagnitude(nextGuess - currentGuess) < tolerance)
            {
                converged = true;
                currentGuess = nextGuess;
                break;
            }

            currentGuess = nextGuess;
            iterations++;
        }
        
        double residual = ComplexArithmetic.StableMagnitude(function(currentGuess));

        return new ComplexRootResult
        {
            Root = currentGuess,
            Residual = residual,
            Iterations = iterations,
            Converged = converged
        };
    }
}