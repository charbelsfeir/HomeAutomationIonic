#!/bin/bash
echo 681998 | sudo -S chmod 777 /dev/ttyACM0
echo 681998 | sudo -S chmod 777 /dev/ttyACM1
make -j4 all
./main
