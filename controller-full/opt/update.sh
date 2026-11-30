#!/bin/sh

#LOCAL UPDATE
if [ ! -f /opt/monitor.tar.gz  ]
then
    echo "/opt/monitor.tar.gz not found, break localupdating"
else
    echo "LocalUpdating monitor..."
    cd /opt
    tar -xvzf monitor.tar.gz
    if [ -f /opt/install.sh  ]
    then
        chmod +x /opt/install.sh
        /opt/install.sh
    fi

    rm /opt/monitor.tar.gz
    sync
    #/usr/bin/beep 15 &
fi

#SD OR USB 
if [ ! -e "/media/udisk" -a ! -e "/media/sdcard" ]
then
    echo "/media/sda1 null"
    exit 0
fi

#/sbin/mdev -s

#if [ -f "/media/sda1/ts_cal" -o -f "/media/mmcblk0p1/ts_cal" ]
#then
#    echo "Calibrate touchscreen..."
#    source /etc/profile
#    wr /usr/local/tslib/bin/ts_calibrate
#    beep 1
#fi

#UPDATE FROM SD CARD
if [ ! -f "/media/sdcard/monitor.tar.gz"   ]
then
    echo "file /media/sdcard/monitor.tar.gz SDCARD NO FOUND, begin to try USB"
else
    echo "Updating monitor from SD CARD..."
    cp -f /media/sdcard/monitor.tar.gz /tmp
    cd /opt
    tar -xvf /tmp/monitor.tar.gz
    if [ -f /opt/install.sh   ]
    then
        chmod +x /opt/install.sh
        /opt/install.sh
    fi
    #/usr/bin/beep 15 &
fi

#RE UPDATE FROM USB
if [ ! -f "/media/udisk/monitor.tar.gz"   ]
then
    echo "/media/udisk/monitor.tar.gz null"
else
    echo "Updating monitor from USB DEVICE..."
    cp -f /media/udisk/monitor.tar.gz /tmp
    cd /opt
    tar -xvf /tmp/monitor.tar.gz
    if [ -f "/opt/install.sh"   ]
    then
        chmod +x /opt/install.sh
        /opt/install.sh
    fi
    #/usr/bin/beep 15 &
fi
