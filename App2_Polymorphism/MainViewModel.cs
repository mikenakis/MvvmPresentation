namespace App2_Polymorphism;

using ViewModelHelpers;
using Sys = System;

public class MainViewModel : BaseViewModel
{
	private PaymentMethodViewModel currentPaymentMethod;

	public MainViewModel()
	{
		currentPaymentMethod = new CreditCardPaymentViewModel();
	}

	public PaymentType SelectedPaymentType { get; set => SetProperty( ref field, value ); } = PaymentType.CreditCard;

	public PaymentMethodViewModel CurrentPaymentMethod { get => currentPaymentMethod; private set => SetProperty( ref currentPaymentMethod, value ); }

	protected override void OnPropertyChanged( string? propertyName = null )
	{
		base.OnPropertyChanged( propertyName );

		switch( propertyName )
		{
			case nameof( SelectedPaymentType ):
				onPaymentTypeChanged();
				break;
		}

		void onPaymentTypeChanged()
		{
			CurrentPaymentMethod = SelectedPaymentType switch
			{
				PaymentType.CreditCard => new CreditCardPaymentViewModel(),
				PaymentType.PayPal => new PayPalPaymentViewModel(),
				PaymentType.Crypto => new CryptoPaymentViewModel(),
				_ => throw new Sys.ArgumentOutOfRangeException()
			};
		}
	}
}