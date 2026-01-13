using PcInventory.Domain.Common;

namespace PcInventory.Domain.Entities;

public class MainBoard : BaseEntity
{
    public string Brand { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;

    public int Usb2Count { get; private set; }
    public int Usb3Count { get; private set; }
    public int UsbCCount { get; private set; }

    public int MaxRamGb { get; private set; }

    public ICollection<MainBoardSupportedCpu> SupportedCpus { get; private set; } = new List<MainBoardSupportedCpu>();
    public ICollection<MainBoardSupportedGpu> SupportedGpus { get; private set; } = new List<MainBoardSupportedGpu>();

    private MainBoard() { }

    public MainBoard(string brand, string model, int usb2, int usb3, int usbC, int maxRamGb)
    {
        Update(brand, model, usb2, usb3, usbC, maxRamGb);
    }

    public void Update(string brand, string model, int usb2, int usb3, int usbC, int maxRamGb)
    {
        if (string.IsNullOrWhiteSpace(brand)) throw new ArgumentException("Brand is required", nameof(brand));
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Model is required", nameof(model));
        if (usb2 < 0 || usb3 < 0 || usbC < 0) throw new ArgumentOutOfRangeException("USB counts must be non-negative");
        if (maxRamGb <= 0) throw new ArgumentOutOfRangeException(nameof(maxRamGb));

        Brand = brand;
        Model = model;
        Usb2Count = usb2;
        Usb3Count = usb3;
        UsbCCount = usbC;
        MaxRamGb = maxRamGb;
    }
}
