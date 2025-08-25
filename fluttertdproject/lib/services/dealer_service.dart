import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/dealer.dart';

class DealerService {
  static const String baseUrl = "http://172.17.143.61:5034/api/Dealer";

  static Future<List<Dealer>> getAllDealers() async {
    final response = await http.get(Uri.parse(baseUrl));

    if (response.statusCode == 200) {
      final List<dynamic> data = json.decode(response.body);
      return data.map((item) => Dealer.fromJson(item)).toList();
    } else {
      throw Exception("Gagal memuat dealer");
    }
  }
}
