namespace App2_Polymorphism;

using CommonLib;
using Sys = System;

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