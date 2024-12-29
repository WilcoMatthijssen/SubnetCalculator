# SubnetCalculator  
SubnetCalculator is a program to plan and calculate the size of your network.  

![image](SubnetCalculator/Properties/Demo.gif)

## Installation

**You can get the latest version by clicking [here](https://github.com/WilcoMatthijssen/SubnetCalculator/blob/master/SubnetCalculator.exe).**

Works on Windows 10. Other operating systems could work, but I haven't tested it.

*This program is unsigned which means Windows will complain that this program could be unsafe.*
  

## How to use
For the subnet calculator to work it needs 2 things: an **IP address** and a **prefix**.  
The IP

The IP address box allows public and private IP addresses. It can be set by typing it in the left part of the top purple box.  

![image](SubnetCalculator/Properties/IPdemo.PNG)

The prefix is a number between 8 and 30 and can be set by typing it in the prefix textbox (the area after the / in the top purple box) or the slider below that.  

![image](SubnetCalculator/Properties/Prefixdemo.PNG)
![image](SubnetCalculator/Properties/Prefixdemo1.PNG)

When that's done it automatically calculates all the things seen below.

- Network ID  
The network ID is the portion of an IP address that identifies the TCP/IP network on which a host resides.  
![image](SubnetCalculator/Properties/NtwrkID.PNG)


- Broadcast ID  
Broadcast address is the last address in the network, and it is used for addressing all the nodes in the network at the same time.  
![image](SubnetCalculator/Properties/NtwrkID.PNG)


- First IP & Last IP  
First and last usable IP in network.  
![image](SubnetCalculator/Properties/IPRange.PNG)


- Subnet mask & Wildcard mask  
Bits specifying what is used for the network/subnet and what isn't.  
![image](SubnetCalculator/Properties/Mask.PNG)

- Hosts  
Amount of usable hosts with this network.  
![image](SubnetCalculator/Properties/Hosts.PNG)


## Future developments
If there is demand and or I have motivation to work on this project these are the things I'd like to work on.

- [ ] Add support for IPv6
- [ ] Make the program signed
- [ ] Separate string to int conversion from the subnetcalculator class
- [ ] Remove or make the use of the slider clearer.












