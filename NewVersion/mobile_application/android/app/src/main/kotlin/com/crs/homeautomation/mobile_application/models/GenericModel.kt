package com.crs.homeautomation.mobile_application.models

import com.fasterxml.jackson.annotation.JsonProperty
import kotlin.reflect.jvm.internal.impl.load.kotlin.JvmType

open class GenericModel {
    @JsonProperty("topic")
    lateinit var topic: String

    @JsonProperty("message")
    lateinit var message: String
}