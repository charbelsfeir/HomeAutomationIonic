package com.crs.homeautomation.mobile_application

import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.os.Build
import android.widget.Toast
import java.lang.Exception

class StartAppOnBoot : BroadcastReceiver()
{

    override fun onReceive(context: Context?, intent: Intent?) {
        if (Intent.ACTION_BOOT_COMPLETED == intent!!.action) {
//            val i = Intent(context, MainActivity::class.java)
//            i.addFlags(Intent.FLAG_ACTIVITY_NEW_TASK)
            if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
                context!!.startForegroundService(Intent(context, NotificationService::class.java))

            }else
            {
                context!!.startService(Intent(context, NotificationService::class.java))
            }
        }
    }
}