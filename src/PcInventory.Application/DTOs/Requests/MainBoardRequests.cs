namespace PcInventory.Application.DTOs.Requests;

public sealed record CreateMainBoardRequest(string Brand, string Model, int Usb2Count, int Usb3Count, int UsbCCount, int MaxRamGb);
public sealed record UpdateMainBoardRequest(string Brand, string Model, int Usb2Count, int Usb3Count, int UsbCCount, int MaxRamGb);
