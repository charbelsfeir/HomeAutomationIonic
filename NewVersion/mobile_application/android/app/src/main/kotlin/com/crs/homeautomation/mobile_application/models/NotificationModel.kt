package com.crs.homeautomation.mobile_application.models
import com.fasterxml.jackson.annotation.JsonProperty
//import kotlinx.serialization.Serializable
//import kotlinx.serialization.json.*

class NotificationModel /*(val content:String, val title:String, val alertLevel:Int)*/ {
    @JsonProperty("content")
    lateinit var content: String

    @JsonProperty("title")
    lateinit var title: String

    @JsonProperty("alertLevel")
    var alertLevel: Int = -1

    @JsonProperty("dateTime")
    var dateTime: Long = 0
}