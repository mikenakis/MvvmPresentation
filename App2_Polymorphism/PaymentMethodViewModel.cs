namespace App2_Polymorphism;

using ViewModelHelpers;

public enum PaymentType
{
	CreditCard,
	PayPal,
	Crypto
}

public abstract class PaymentMethodViewModel : BaseViewModel
{
	public abstract string Name { get; }
}

public class CreditCardPaymentViewModel : PaymentMethodViewModel
{
	public override string Name => "Credit Card";

	public string CardNumber { get; set => SetProperty( ref field, value ); } = "4111-2222-3333-4444";
}

public class PayPalPaymentViewModel : PaymentMethodViewModel
{
	public override string Name => "PayPal Account";

	public string Email { get; set => SetProperty( ref field, value ); } = "user@example.com";
}

public class CryptoPaymentViewModel : PaymentMethodViewModel
{
	public override string Name => "Crypto Wallet";

	public string WalletAddress { get; set => SetProperty( ref field, value ); } = "0x71C...8976";
}
