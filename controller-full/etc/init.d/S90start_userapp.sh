#!/bin/sh
SET_ETH0="/etc/init.d/ifconfig-eth0"
SYNC_CLOCK="/sbin/hwclock -s"
#INIT_CAN0="ip link set can0 type can bitrate 125000 restart-ms 1000"
#INIT_CAN1="ip link set can1 type can bitrate 250000 restart-ms 1000"
HW_INIT() {
#    $INIT_CAN0
#    $INIT_CAN1
    $SET_ETH0
    $SYNC_CLOCK
}

USE_CORE="ulimit -c unlimited"
UPDATE_APP="/bin/update.sh"
START_APP="/bin/start.sh &"
start() {
    $UPDATE_APP
    HW_INIT
    $USER_CORE
    $START_APP
}

case "$1" in
  start)
  	start
	;;
  *)
	echo "Usage: $0 {start}"
	exit 1
esac
#beep 1
exit $?

