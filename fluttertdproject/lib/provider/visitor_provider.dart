import 'package:flutter/material.dart';
import '../models/visitor.dart';
import '../services/visitor_service.dart';

class VisitorProvider with ChangeNotifier {
  Visitor? _visitor;

  Visitor? get visitor => _visitor;

  Future<void> createVisitor(Visitor visitor) async {
    final visitorId = await VisitorService.createVisitor(visitor);
    if (visitorId != null) {
      _visitor = Visitor(
        visitorId: visitorId,
        visitorName: visitor.visitorName,
        gender: visitor.gender,
        phone: visitor.phone,
        email: visitor.email,
        createdDate: visitor.createdDate,
      );
      notifyListeners();
    }
  }
}
