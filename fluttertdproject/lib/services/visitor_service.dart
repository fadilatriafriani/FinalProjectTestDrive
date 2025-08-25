import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/visitor.dart';

class VisitorService {
  static const String baseUrl = "http://172.17.143.61:5034/api/Visitor";

  static Future<int?> createVisitor(Visitor visitor) async {
  final url = Uri.parse(baseUrl);
  final headers = {"Content-Type": "application/json"};
  final body = json.encode(visitor.toJson());

  // 🔍 Debug Log: Tampilkan data yang akan dikirim
  print("📤 [DEBUG] Sending POST to $url");
  print("📝 [DEBUG] Headers: $headers");
  print("📦 [DEBUG] Body: $body");

  final response = await http.post(url, headers: headers, body: body);

  // 🔍 Debug Log: Tampilkan status dan isi response dari server
  print("📥 [DEBUG] Response Status Code: ${response.statusCode}");
  print("📥 [DEBUG] Response Body: ${response.body}");

  if (response.statusCode == 200) {
    final jsonData = json.decode(response.body);
    return jsonData['VisitorId']; // tergantung dari bentuk response
  } else {
    // Cetak pesan error untuk membantu debugging
    throw Exception("❌ Gagal membuat visitor. Status: ${response.statusCode}\nBody: ${response.body}");
  }
}
}

