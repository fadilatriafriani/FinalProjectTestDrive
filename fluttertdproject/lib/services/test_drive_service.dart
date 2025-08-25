import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/test_drive.dart';

class TestDriveService {
  static const String baseUrl = "http://172.17.143.61:5034/api/TestDrive";

   static Future<bool> submitTestDrive(TestDriveInsert testDrive) async { 
    final response = await http.post( 
      Uri.parse(baseUrl), 
      headers: {"Content-Type": "application/json"}, 
      body: json.encode(testDrive.toJson()), ); 
      
      if (response.statusCode == 200) { 
        return true; 
      } else { 
        throw Exception("Gagal mengirim pengajuan test drive"); 
      } 
    } 
}
