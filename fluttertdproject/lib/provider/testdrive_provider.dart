import 'package:flutter/material.dart';
import '../models/test_drive.dart';
import '../services/test_drive_service.dart';

class TestDriveProvider with ChangeNotifier { 
  bool _isSubmitted = false; 
  
  bool get isSubmitted => _isSubmitted; 
  
  Future<void> submitTestDrive(TestDriveInsert data) async { 
    final success = await TestDriveService.submitTestDrive(data); 
    _isSubmitted = success; 
    notifyListeners(); 
  } 
  
  void reset() { 
    _isSubmitted = false; 
    notifyListeners(); 
  } 
}
