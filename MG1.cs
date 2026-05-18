class MG1_Queue
{
    private double lambda;
    private double mu;
    private double variance; // service time variance

    public MG1_Queue(double lambda, double mu, double variance)
    {
        if (lambda <= 0 || mu <= 0)
            throw new ArgumentException("Rates must be positive.");
        if (lambda >= mu)
            throw new ArgumentException("System unstable.");
        if (variance < 0)
            throw new ArgumentException("Variance cannot be negative.");

        this.lambda = lambda;
        this.mu = mu;
        this.variance = variance;
    }

    public double Rho()
    {
        return lambda / mu;
    }

    public double Lq()
    {
        double r = Rho();
        return (Math.Pow(lambda, 2) * variance + Math.Pow(r, 2)) / (2 * (1 - r));
    }

    public double Wq()
    {
        return Lq() / lambda;
    }

    public double W()
    {
        return Wq() + (1.0 / mu);
    }

    public double L()
    {
        return lambda * W();
    }

    public void PrintResults()
    {
        Console.WriteLine("\n--- M/G/1 Results ---");
        Console.WriteLine($"Lq = {Lq()}");
        Console.WriteLine($"Wq = {Wq()}");
        Console.WriteLine($"W  = {W()}");
        Console.WriteLine($"L  = {L()}");
    }
}