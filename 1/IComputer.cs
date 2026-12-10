
  public interface IComputer
  {
    TypeofProcessor TypeofProcessor { get; set; }
    Maker Maker { get; set; }
    TypeOfOS Os { get; set; }

    double CpuClock { get; set; }
    int RAM { get; set; }
    List<string> InstalledSoft { get; set; }
    List<string> Users { get; set; }
  }
