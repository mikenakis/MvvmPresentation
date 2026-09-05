namespace App2_Polymorphism;

using CommonLib;
using Sys = System;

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

public class MainViewModel : BaseViewModel
{
	private PaymentMethodViewModel currentPaymentMethod;

	public MainViewModel()
	{
		currentPaymentMethod = new CreditCardPaymentViewModel();
	}

	public PaymentType SelectedPaymentType
	{
		get;
		set
		{
			if( SetProperty( ref field, value ) )
			{
				// Instantiate corresponding derived ViewModel
				CurrentPaymentMethod = value switch
				{
					PaymentType.CreditCard => new CreditCardPaymentViewModel(),
					PaymentType.PayPal => new PayPalPaymentViewModel(),
					PaymentType.Crypto => new CryptoPaymentViewModel(),
					_ => throw new Sys.ArgumentOutOfRangeException()
				};
			}
		}
	} = PaymentType.CreditCard;

	public PaymentMethodViewModel CurrentPaymentMethod
	{
		get => currentPaymentMethod;
		private set => SetProperty( ref currentPaymentMethod, value );
	}
}