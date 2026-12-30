namespace DS9.Domain;
public sealed record EstimateLine(string Code,int Quantity,decimal Price);
public sealed class Estimate {
  private readonly List<EstimateLine> lines=new();
  public void Add(string code,int quantity,decimal price) {
    ArgumentException.ThrowIfNullOrWhiteSpace(code);
    if(quantity<=0||price<0||decimal.Round(price,2)!=price) throw new ArgumentException("Invalid GBP amount or quantity");
    lines.Add(new(code.Trim(),quantity,price));
  }
  public decimal Subtotal=>lines.Sum(l=>l.Quantity*l.Price);
  public decimal Total(decimal discount) {
    if(discount is <0 or >100) throw new ArgumentOutOfRangeException(nameof(discount));
    return decimal.Round(Subtotal*(1-discount/100),2,MidpointRounding.AwayFromZero);
  }
}
