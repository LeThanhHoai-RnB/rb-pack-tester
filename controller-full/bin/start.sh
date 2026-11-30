#!/bin/sh
echo "Starting monitor..."
echo 1 > /sys/class/leds/beep/brightness
usleep 1000000
echo 0 > /sys/class/leds/beep/brightness

source /etc/profile  

#Update monitor.tar.gz
#/bin/update.sh

#sync clock
hwclock -s 

#the time of commit file buffer:5S
echo "500" > /proc/sys/vm/dirty_expire_centisecs
echo "500" > /proc/sys/vm/dirty_writeback_centisecs

# hh-add fonts-qt 
#export QT_QWS_FONTDIR=/opt
#export QWS_DISPLAY="LinuxFB:mmWidth160:0"
#export QWS_SIGE="800*600"
  
#set can
#ip link set can0 type can bitrate 250000 restart-ms 1000                      
#ip link set can0 up                                                           
#ip link set can1 type can bitrate 1000000 restart-ms 1000                     
#ip link set can1 up

#set ip
ifconfig lo 127.1.1.1                                                                 
#/etc/init.d/ifconfig-eth0

#UTF8
#export LANG=zh_CN.UTF-8                                                                                             
#export LC_CTYPE=zh_CN.utf8          

#core files by default-gdb
ulimit -c unlimited

#calibrate
#if [ ! -f /etc/pointercal ]                                                                                  
#then                                                                                                         
#    echo "Please calibrate the touchscreen"                                                                  
#        wr /usr/local/tslib/bin/ts_calibrate && reboot &                                                              
#fi   

#BTS_lib
#export LD_LIBRARY_PATH=$LD_LIBRARY_PATH:/opt/BatteryDetect/lib
                      
#QT App
cd /opt/BatteryDetect/bin
#cd /opt
#./LogPrint &                                         
./battery_detect 1>/dev/null 2>/dev/null &
#./battery_detect -qws -nokeyboard 1>/dev/null 2>/dev/null &
#./hello &
cd /opt/PeripherManager
./periper_manager &
