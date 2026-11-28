using TerminaCore.Graphics;

public class BankCore
{
    private int _sum = 0;
    private int _intention = 0;
    private bool _isIntention = false;

    public int Sum => _sum;
    public int Intention => _intention;
    public bool IsIntention => _isIntention;
    public Texture Texture { get; }
    public Texture IntentionTexture { get; } = new("       =     ");

    public ConsoleColor? DefaultSumColor { get; set; } = ConsoleColor.Gray;
    public ConsoleColor? PositiveIntentionColor { get; set; } = ConsoleColor.Green;
    public ConsoleColor? NegativeIntentionColor { get; set; } = ConsoleColor.DarkYellow;
    public ConsoleColor? NegativeSumColor { get; set; } = ConsoleColor.Red;

    public event Action? OnIntentionIn;
    public event Action? OnIntentionOut;

    public BankCore(int initialSum = 0)
    {
        _sum = Math.Clamp(initialSum, -999, 999);
        Texture = new Texture(_sum.ToString().PadLeft(4));
        UpdateSumTexture();
    }

    public bool CanAfford() => _sum + _intention >= 0;

    public virtual void IntentionToSummarize(int sum)
    {
        _intention += sum;
        if (_intention == 0)
        {
            CancelIntention();
            return;
        }

        _isIntention = true;
        UpdateIntention();
        OnIntentionIn?.Invoke();
    }

    public virtual void CancelIntention()
    {
        if (!_isIntention && _intention == 0)
            return;

        _intention = 0;
        _isIntention = false;
        OnIntentionOut?.Invoke();
    }

    public virtual void ApplyIntention()
    {
        _sum = Math.Clamp(_sum + _intention, -999, 999);
        UpdateSumTexture();
        CancelIntention();
    }

    private void UpdateSumTexture()
    {
        _sum.ToString().PadLeft(4).AsSpan().CopyTo(Texture.Buffer);
        Texture.ForegroundColor = _sum < 0 ? NegativeSumColor : DefaultSumColor;
    }

    protected virtual void UpdateIntention()
    {
        int projected = Math.Clamp(_sum + _intention, -999, 999);

        if (_intention < 0)
        {
            IntentionTexture.ForegroundColor = NegativeIntentionColor;
            IntentionTexture.Buffer[1] = '-';
        }
        else
        {
            IntentionTexture.ForegroundColor = PositiveIntentionColor;
            IntentionTexture.Buffer[1] = '+';
        }

        if (projected < 0)
        {
            IntentionTexture.ForegroundColor = NegativeSumColor;
        }

        Math.Abs(_intention).ToString().PadLeft(3).AsSpan().CopyTo(IntentionTexture.Buffer.AsSpan(3));
        projected.ToString().PadLeft(4).AsSpan().CopyTo(IntentionTexture.Buffer.AsSpan(9));
    }
}