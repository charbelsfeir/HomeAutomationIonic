#ifndef led_lcd_H
#define led_lcd_H
#include <Adafruit_GFX.h>
#include <Adafruit_NeoMatrix.h>
#include <Adafruit_NeoPixel.h>
#ifndef PSTR
#define PSTR // Make Arduino Due happy
#endif
#define LCD_PIN 5
#define OffPin 4
Adafruit_NeoMatrix matrix = Adafruit_NeoMatrix(32, 8, LCD_PIN,
                                               //NEO_TILE_TOP   + NEO_TILE_LEFT   + NEO_TILE_ROWS   + NEO_TILE_PROGRESSIVE +
                                               NEO_MATRIX_TOP + NEO_MATRIX_LEFT +
                                                   NEO_MATRIX_COLUMNS + NEO_MATRIX_ZIGZAG,
                                               NEO_RGB + NEO_KHZ800);
const uint16_t colors[] = {
    matrix.Color(255, 0, 0), matrix.Color(0, 255, 0), matrix.Color(0, 0, 255), matrix.Color(0, 0, 0)};
int MATRIX_WIDTH = matrix.width();

void printString(char *msg, int color, int cur, int len)
{
    //if(isBlinking)
    //{
    matrix.setTextColor(colors[color]);
    //while (--cur > -len)
    //{
    matrix.fillScreen(0);
    matrix.setCursor(cur, 0);
    matrix.print(msg);
    matrix.show();
    // }
    //else{
    //matrix.fillScreen(0);
    // matrix.show();
    //}
    // delay(20); //charactere speed
    //}
}

void printInPlace(char *msg, int color, int cur)
{
    if (isSomethingToWrite)
    {
        if (isBlinking)
        {
            if (isSomethingWrong)
            {
                matrix.setTextColor(matrix.Color(0, 255, 0));
                Serial.print(msg);
                Serial.print("\t");
                Serial.println(isSomethingWrong);
            }
            else
                matrix.setTextColor(matrix.Color(255, 0, 0));
            matrix.fillScreen(0);
            matrix.setCursor(cur, 0);
            matrix.print(msg);
            matrix.show();
            //       digitalWrite(buzzerPin, HIGH);
        }
        else
        {
            matrix.fillScreen(0);
            matrix.show();
            //          digitalWrite(buzzerPin, LOW);
        }
        //isBlinking=!isBlinking;
    }

    //delay(20);
}
#endif