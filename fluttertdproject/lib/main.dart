import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import 'provider/visitor_provider.dart';
import 'provider/dealer_provider.dart';
import 'provider/dealer_car_provider.dart';
import 'provider/testdrive_provider.dart';
import 'screens/test_drive_form_screen.dart';
import 'screens/landing_screen.dart';

void main() {
  
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_) => VisitorProvider()),
        ChangeNotifierProvider(create: (_) => DealerProvider()),
        ChangeNotifierProvider(create: (_) => DealerCarProvider()),
        ChangeNotifierProvider(create: (_) => TestDriveProvider()),
      ],
      child: MaterialApp(
        debugShowCheckedModeBanner: false,
        title: 'Test Drive App',
        theme: ThemeData(
          primarySwatch: Colors.blue,
          useMaterial3: true,
        ),
        home: const LandingScreen(),
      ),
    );
  }
}
