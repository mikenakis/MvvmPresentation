namespace WinFormsApp1;

public partial class OrderForm : Form
{
	public TextBox? QtyBox;
	public Label? TotalLabel;
	public Label? WarningLabel;
	public Button? OkButton;

	public OrderForm()
	{
		InitializeComponent();
		OrderForm orderForm = this;

#pragma warning disable IDE2001 // Embedded statements must be on their own line

		orderForm.Text = "Order Entry"; orderForm.Width = 400; orderForm.Height = 200;
		orderForm.Controls.Add( new Label { Text = "Quantity:", Left = 20, Top = 20, Width = 80 } );
		orderForm.QtyBox = new TextBox { Left = 110, Top = 20, Width = 60, Text = "1" };
		orderForm.Controls.Add( orderForm.QtyBox );
		orderForm.Controls.Add( new Label { Text = "Total:", Left = 20, Top = 40, Width = 80 } );
		orderForm.TotalLabel = new Label { Text = "0", Left = 20, Top = 60, Width = 200 };
		orderForm.Controls.Add( orderForm.TotalLabel );
		orderForm.WarningLabel = new Label { Visible = false, Text = "Not enough stock!", ForeColor = Color.Red, Left = 20, Top = 90, Width = 200 };
		orderForm.Controls.Add( orderForm.WarningLabel );
		orderForm.OkButton = new Button { Text = "OK", Left = 120, Top = 190, Width = 200 };
		orderForm.Controls.Add( orderForm.OkButton );

		ApplicationLogic applicationLogic = new ApplicationLogic();

		orderForm.QtyBox.TextChanged += ( s, e ) =>
		{
			int qty = int.Parse( orderForm.QtyBox.Text );
			decimal total = qty * applicationLogic.UnitPrice;
			orderForm.TotalLabel.Text = total.ToString( "C" );
			orderForm.WarningLabel.Visible = qty > applicationLogic.Stock;
			orderForm.OkButton.Enabled = qty <= applicationLogic.Stock;
		};

		orderForm.OkButton.Click += ( s, e ) =>
		{
			int qty = int.Parse( orderForm.QtyBox.Text );
			orderForm.Close();
			applicationLogic.SaveOrderToDatabase( qty );
			MessageBox.Show( $"Order placed for {qty} items." );
			MainMenu.Open();
		};

	}

	class MainMenu
	{
		public static void Open() { }
	}

	class ApplicationLogic
	{
		public decimal UnitPrice = 19.99m;
		public int Stock = 50;

		public void SaveOrderToDatabase( int qty )
		{
		}
	}
}
