using System.ComponentModel;


namespace CIL_ProdEng_Library.DTOs;

public class Stencil : INotifyPropertyChanged
{
    private int _ID = 0;
    private string _stencilName = "";
    private string _stencilNumber = "NaN";
    private int _supplierID = 1;
    private string _supplier = "";
    private int _sideID = 1;
    private string _side = "";
    private bool _isNanoCoat;
    private bool _isStepped;
    private string _PO_Number = "";
    private DateOnly? _orderDate;
    private DateOnly? _receivedDate;
    private bool _isObsolete;
    private bool _isScrapped;
    private int _stencilTypeID = 1;
    private string _stencilType = "";
    private int _stencilThicknessID = 1;
    private string _stencilThickness = "";
    private int _orderedByID = 1;
    private string _orderedBy = "";
    private int _locationID = 0;
    private string _location = "Unknown";
    private string _notes = "";
    private int? _previousKnownLocationID = 0;
    private string _previousKnownLocation = "";

    public int ID { get => _ID; set { _ID = value; OnPropertyChanged(nameof(ID)); } } // Default ID is 0, which indicates a new stencil that hasn't been saved yet.
    public string StencilName { get => _stencilName; set { _stencilName = value; OnPropertyChanged(nameof(StencilName)); } }
    public string StencilNumber { get => _stencilNumber; set { _stencilNumber = (value == "")? "NaN" : value; OnPropertyChanged(nameof(StencilNumber)); } }
    public int SupplierID { get => _supplierID; set { _supplierID = value; OnPropertyChanged(nameof(SupplierID)); } }
    public string Supplier { get => _supplier; set { _supplier = value; OnPropertyChanged(nameof(Supplier)); } }
    public int SideID { get => _sideID; set { _sideID = value; OnPropertyChanged(nameof(SideID)); } }
    public string Side { get => _side; set { _side = value; OnPropertyChanged(nameof(Side)); } }
    public bool isNanoCoat { get => _isNanoCoat; set { _isNanoCoat = value; OnPropertyChanged(nameof(isNanoCoat)); } }
    public bool isStepped { get => _isStepped; set { _isStepped = value; OnPropertyChanged(nameof(isStepped)); } }
    public string PO_Number { get => _PO_Number; set { _PO_Number = value; OnPropertyChanged(nameof(PO_Number)); } }
    public DateOnly? OrderDate { get => _orderDate; set { _orderDate = value; OnPropertyChanged(nameof(OrderDate)); } }
    public DateOnly? ReceivedDate { get => _receivedDate; set { _receivedDate = value; OnPropertyChanged(nameof(ReceivedDate)); } }
    public bool isObsolete { get => _isObsolete; set { _isObsolete = value; OnPropertyChanged(nameof(isObsolete)); } }
    public bool isScrapped { get => _isScrapped; set { _isScrapped = value; OnPropertyChanged(nameof(isScrapped)); } }
    public int StencilTypeID { get => _stencilTypeID; set { _stencilTypeID = value; OnPropertyChanged(nameof(StencilTypeID)); } }
    public string StencilType { get => _stencilType; set { _stencilType = value; OnPropertyChanged(nameof(StencilType)); } }
    public int StencilThicknessID { get => _stencilThicknessID; set { _stencilThicknessID = value; OnPropertyChanged(nameof(StencilThicknessID)); } }
    public string StencilThickness { get => _stencilThickness; set { _stencilThickness = value; OnPropertyChanged(nameof(StencilThickness)); } }
    public int OrderedByID { get => _orderedByID; set { _orderedByID = value; OnPropertyChanged(nameof(OrderedByID)); } }
    public string OrderedBy { get => _orderedBy; set { _orderedBy = value; OnPropertyChanged(nameof(OrderedBy)); } }
    public int LocationID { get => _locationID; set { _locationID = value; OnPropertyChanged(nameof(LocationID)); } }
    public string? Location { get => _location; set { _location = (value is null || value == "") ? "Unknown" : value; OnPropertyChanged(nameof(Location)); } }
    public string Notes { get => _notes; set { _notes = value; OnPropertyChanged(nameof(Notes)); } }  
    public int? PreviousKnownLocationID {  get => _previousKnownLocationID; set { _previousKnownLocationID = value; OnPropertyChanged(nameof(PreviousKnownLocationID)); } }
    public string PreviousKnownLocation { get => _previousKnownLocation; set { _previousKnownLocation = value; OnPropertyChanged(nameof(PreviousKnownLocation)); } }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
