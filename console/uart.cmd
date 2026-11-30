
RAW:03
printenv bootargs
printenv bootcmd
printenv bootcmd_stm32mp
printenv loadaddr kernel_addr_r fdt_addr_r fdtcontroladdr
load mmc 1:2 0xc4000000 /mmc1_extlinux/stm32mp157c-ya157c-v2_extlinux.conf
md.b 0xc4000000 0x200
echo RB-OK
load mmc 1:2 0xc4000000 /mmc1_extlinux/stm32mp157c-ya157c-v2_extlinux.conf
md.b 0xc4000000 0x200
ls mmc 1:2 /
setenv bootargs root=PARTUUID=491f6117-415d-4f53-88c9-6e0de54deac6 rootwait ro console=ttySTM0,115200 isolcpus=1 init=/bin/sh
load mmc 1:2 0xc2000000 /uImage
load mmc 1:2 0xc7000000 /uInitrd
load mmc 1:2 0xc6000000 /stm32mp157c-ya157c-v2.dtb
bootm 0xc2000000 0xc7000000:0x376c9e 0xc6000000
id
mount
cat /proc/cmdline
mount -o remount,rw /
grep -iE 'PermitRootLogin|PasswordAuthentication|PubkeyAuthentication' /etc/ssh/sshd_config
grep -v '^#' /etc/passwd | head -20
mkdir -p /root/.ssh
echo 'ssh-ed25519 AAAAC3NzaC1lZDI1NTE5AAAAIB8DOheG7f27iN2Y0zcy0Nk7v+nBGMleMGuBmJTrmyx1 rb-a9-controller' >> /root/.ssh/authorized_keys
chmod 700 /root/.ssh && chmod 600 /root/.ssh/authorized_keys
cat /root/.ssh/authorized_keys
sync
reboot -f
1
