import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/dealer_car.dart';

class DealerCarService {
  static const String baseUrl = "http://172.17.143.61:5034/api/DealerCar";

  static Future<List<DealerCar>> getCarsByDealer(int dealerId) async {
    final response = await http.get(Uri.parse("$baseUrl/ByDealer/$dealerId"));

    if (response.statusCode == 200) {
      final List<dynamic> data = json.decode(response.body);
      return data.map((item) => DealerCar.fromJson(item)).toList();
    } else {
      throw Exception("Gagal memuat mobil berdasarkan dealer");
    }
  }
}

// http://10.0.2.2:5034/api/DealerCar
//172.17.143.61:5034

