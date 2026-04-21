namespace PortfolioGuard.Core.Exceptions;

/// <summary>
/// Base exception for PortfolioGuard application
/// </summary>
public class PortfolioGuardException : Exception
{
    public PortfolioGuardException(string message) : base(message) { }
    public PortfolioGuardException(string message, Exception inner) : base(message, inner) { }
}

public class SecurityNotFoundException : PortfolioGuardException
{
    public SecurityNotFoundException(string ticker) 
        : base($"Security with ticker '{ticker}' not found.") { }
}

public class PortfolioNotFoundException : PortfolioGuardException
{
    public PortfolioNotFoundException(string portfolioId) 
        : base($"Portfolio with ID '{portfolioId}' not found.") { }
}

public class InvalidScenarioException : PortfolioGuardException
{
    public InvalidScenarioException(string message) : base(message) { }
}
