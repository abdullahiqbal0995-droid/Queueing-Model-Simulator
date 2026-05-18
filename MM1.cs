using System;

public class MM1_Queue
{
    private double lambda;
    private double mu;

    public MM1_Queue(double lambda, double mu)
    {
        if (lambda <= 0)
            throw new ArgumentException("lambda must be positive.");
        if (mu <= 0)
            throw new ArgumentException("mu must be positive.");
        if (lambda >= mu)
            throw new ArgumentException("System is unstable.");

        this.lambda = lambda;
        this.mu = mu;
    }

    public double Rho() => lambda / mu;
    public double Lq() => (Math.Pow(Rho(), 2)) / (1 - Rho());
    public double Wq() => Lq() / lambda;
    public double W() => Wq() + (1 / mu);
    public double L() => lambda * W();
    public double P0() => 1 - Rho();

    public void PrintResults()
    {
        Console.WriteLine("\n--- M/M/1 ---");
        Console.WriteLine($"Lq = {Lq()}");
        Console.WriteLine($"Wq = {Wq()}");
        Console.WriteLine($"W  = {W()}");
        Console.WriteLine($"L  = {L()}");
        Console.WriteLine($"P0 = {P0()}");
    }
}