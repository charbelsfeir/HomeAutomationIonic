import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';

class HomeButton extends StatelessWidget {
  HomeButton(
      {Key? key, required this.textContent, required this.callbackFunction})
      : super(key: key);

  String textContent;
  Function callbackFunction;

  @override
  Widget build(BuildContext context) {
    return GestureDetector(
      onTap: () => {
        callbackFunction(),
      },
      child: Container(
        alignment: Alignment.center,
        padding: const EdgeInsets.only(top: 10, bottom: 10),
        child: Text(
          textContent,
          style: GoogleFonts.mcLaren(
            fontStyle: FontStyle.normal,
            fontSize: 20,
            fontWeight: FontWeight.bold,
          ),
        ),
        width: MediaQuery.of(context).size.width * 0.75,
        decoration: BoxDecoration(
          color: Colors.amber.shade800,
          borderRadius: BorderRadius.circular(20),
        ),
      ),
    );
  }
}
