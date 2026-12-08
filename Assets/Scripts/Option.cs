using System;
using System.Collections.Generic;

public class Option
{
    public string optionName;
    public float optionTime;
    public bool isOptionAvailable;
    public Action action;
    public string unavailableReason;
    public List<Property> optionProperty;
    public bool isSelected;

}
