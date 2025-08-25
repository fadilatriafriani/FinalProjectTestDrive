import 'package:flutter/material.dart';
import '../models/dealer.dart';
import '../services/dealer_service.dart';

class DealerProvider with ChangeNotifier {
  List<Dealer> _dealers = [];

  List<Dealer> get dealers => _dealers;

  Future<void> fetchDealers() async {
    _dealers = await DealerService.getAllDealers();
    notifyListeners();
  }
}
