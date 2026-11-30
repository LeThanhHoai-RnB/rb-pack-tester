#!/bin/sh
cd /opt

first_version=`uname -r |awk -F'[.-]' '{print $1}'`
second_version=`uname -r |awk -F'[.-]' '{print $2}'`
third_version=`uname -r |awk -F'[.-]' '{print $3}'`
if [ $first_version == 5 ] && [ $second_version == 4 ] && [ $third_version == 31 ]
then
echo "硬件匹配，开始升级……"
else    
echo "当前内核版本为$first_version.$second_version.$third_version，不为5.4.31。硬件非C8板,升级取消！"
for a in 1 2 3 4 5 6 7 8 9 10
do
echo 1 > /sys/class/leds/beep/brightness
usleep 200000
echo 0 > /sys/class/leds/beep/brightness
usleep 200000
echo 1 > /sys/class/leds/beep/brightness
usleep 200000
echo 0 > /sys/class/leds/beep/brightness
usleep 1000000
done
exit
fi

echo "update lib files"
if [ -f libcan.so ]
then
echo "/lib/libcan.so"
wr rm -f /lib/libcan.so
fi
wr mv -f ./libcan.so /lib

if [ -f libdcac.so ]
then 
echo "/lib/libdcac.so"
wr rm -f /lib/libdcac.so
fi
wr mv ./libdcac.so /lib

if [ -f libcan_tt30.so ]
then 
echo "/lib/libcan_tt30.so"
wr rm -f /lib/libcan_tt30.so
fi
wr mv ./libcan_tt30.so /lib

if [ -f libmodbus.so ]
then
echo "/lib/libmodbus.so"
wr rm -f /lib/libmodbus.so
fi
wr mv ./libmodbus.so /lib

if [ -f lib_aux.so ]
then
echo "/lib/lib_aux.so"
wr rm -f /lib/lib_aux.so
fi
wr mv ./lib_aux.so /lib

if [ -f libnet.so ]
then
echo "/lib/libnet.so"
wr rm -f /lib/libnet.so
fi
wr mv ./libnet.so /lib

if [ -f libcmlcom.so ] && [ ! -f /lib/libcmlcom.so ]
then 
echo "/lib/libcmlcom.so"
wr mv ./libcmlcom.so /lib
fi

if [ -f lib_dbc.so ]
then 
echo "/lib/lib_dbc.so"
wr rm -f /lib/lib_dbc.so
fi
wr mv ./lib_dbc.so /lib

if [ -f libext.so ]
then 
echo "/lib/libext.so"
wr rm -f /lib/libext.so
fi
wr mv ./libext.so /lib

if [ -f librip.so ]
then 
echo "/lib/librip.so"
wr rm -f /lib/librip.so
fi
wr mv ./librip.so /lib

if [ -f librly.so ]
then 
echo "/lib/librly.so"
wr rm -f /lib/librly.so
fi
wr mv ./librly.so /lib

if [ -f libled.so ]
then 
echo "/lib/libled.so"
wr rm -f /lib/libled.so
fi
wr mv ./libled.so /lib

if [ -f CH-D7_CM4.elf ]
then 
echo "/lib/firmware/CH-D7_CM4.elf"
wr rm -f /lib/firmware/CH-D7_CM4.elf
fi
wr mv ./CH-D7_CM4.elf /lib/firmware/

if [ -f telnetd ] && [ ! -f /usr/sbin/telnetd ]
then 
echo "/usr/sbin/telnetd"
wr mv ./telnetd /usr/sbin
fi

if [ -f S80telnetd ] && [ ! -f /etc/init.d/S80telnetd ]
then 
echo "/etc/init.d/S80telnetd"
wr mv ./S80telnetd /etc/init.d
fi

echo "rm dbc_*.cfg"
rm -f /opt/BatteryDetect/log/dbc_*.cfg
rm -f /opt/BatteryDetect/conf/bt*.dat
rm -f /opt/BatteryDetect/log/hisdata_*.dat
rm -f /opt/corefile/core*

wr cp -f /opt/start.sh /bin/

echo "Updating is success!" > /dev/ttymxc0
echo 1 > /sys/class/leds/beep/brightness
usleep 500000
echo 0 > /sys/class/leds/beep/brightness
