
using System.ComponentModel;

namespace CIL_ProdEng_Library.DTOs;

public class StencilLocation : INotifyPropertyChanged
{
    private int iD;
    private string locationCode = "";
    private string locationDescription = "";
    private int stencilID;
    private string stencilNumber = "";
    private bool _isObsolete;


    public int ID { get => iD; set { iD = value; OnPropertyChanged(nameof(ID)); } }
    public string LocationCode { get => locationCode; set { locationCode = value; OnPropertyChanged(nameof(LocationCode)); } }
    public string LocationDescription { get => locationDescription; set { locationDescription = value; OnPropertyChanged(nameof(LocationDescription)); } }
    public int StencilID { get => stencilID; set { stencilID = value; OnPropertyChanged(nameof(StencilID)); } }
    public string StencilNumber { get => stencilNumber; set { stencilNumber = value; OnPropertyChanged(nameof(StencilNumber)); } }
    public bool isObsolete { get => _isObsolete; set { _isObsolete = value; OnPropertyChanged(nameof(isObsolete)); } }


    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
