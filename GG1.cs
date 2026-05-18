class GG1_Queue
{
    private double lambda;
    private double mu;
    private double Ca2; // arrival variability
    private double Cs2; // service variability

    public GG1_Queue(double lambda, double mu, double Ca2, double Cs2)
    {
        if (lambda <= 0 || mu <= 0)
            throw new ArgumentException("Rates must be positive.");
        if (lambda >= mu)
            throw new ArgumentException("System unstable.");

        this.lambda = lambda;
        this.mu = mu;
        this.Ca2 = Ca2;
        this.Cs2 = Cs2;
    }

    public double Rho()
    {
        return lambda / mu;
    }

    public double Wq()
    {
        double r = Rho();
        return (r / (1 - r)) * ((Ca2 + Cs2) / 2.0) * (1.0 / mu);
    }

    public double W()
    {
        return Wq() + (1.0 / mu);
    }

    public double L()
    {
        return lambda * W();
    }

    public double Lq()
    {
        return lambda * Wq();
    }

    public void PrintResults()
    {
        Console.WriteLine("\n--- G/G/1 Results ---");
        Console.WriteLine($"Lq = {Lq()}");
        Console.WriteLine($"Wq = {Wq()}");
        Console.WriteLine($"W  = {W()}");
        Console.WriteLine($"L  = {L()}");
    }
}