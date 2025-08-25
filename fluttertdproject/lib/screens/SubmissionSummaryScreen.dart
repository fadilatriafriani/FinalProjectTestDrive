import 'package:flutter/material.dart';

class SubmissionSummaryScreen extends StatelessWidget {
  final String name;
  final String gender;
  final String phone;
  final String email;
  final String dealerName;
  final String carName;
  final String date;
  final String note;

  const SubmissionSummaryScreen({
    super.key,
    required this.name,
    required this.gender,
    required this.phone,
    required this.email,
    required this.dealerName,
    required this.carName,
    required this.date,
    required this.note,
  });

  Widget _buildInfoRow(String label, String value) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 6),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Text(
            "$label: ",
            style: TextStyle(
              fontWeight: FontWeight.bold,
              color: Colors.blue.shade800,
            ),
          ),
          Expanded(
            child: Text(
              value,
              style: TextStyle(color: Colors.black87),
            ),
          ),
        ],
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text("Submission Summary"),
        backgroundColor: Colors.blue.shade800,
      ),
      body: Padding(
        padding: const EdgeInsets.all(24.0),
        child: Card(
          elevation: 6,
          shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16)),
          child: Padding(
            padding: const EdgeInsets.all(20.0),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Center(
                  child: Icon(Icons.check_circle_outline, color: Colors.green.shade600, size: 60),
                ),
                SizedBox(height: 16),
                Center(
                  child: Text(
                    "Submitted Successfully!",
                    style: TextStyle(
                      fontSize: 22,
                      fontWeight: FontWeight.bold,
                      color: Colors.blue.shade900,
                    ),
                  ),
                ),
                Divider(height: 32, thickness: 2, color: Colors.blue.shade200),
                _buildInfoRow("Name", name),
                _buildInfoRow("Gender", gender),
                _buildInfoRow("Phone", phone),
                _buildInfoRow("Email", email),
                _buildInfoRow("Dealer", dealerName),
                _buildInfoRow("Car", carName),
                _buildInfoRow("Date", date),
                _buildInfoRow("Note", note.isEmpty ? "-" : note),
                SizedBox(height: 30),
                Center(
                  child: ElevatedButton(
                    style: ElevatedButton.styleFrom(
                      backgroundColor: Colors.blue.shade700,
                      padding: EdgeInsets.symmetric(horizontal: 40, vertical: 14),
                      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                      elevation: 4,
                    ),
                    onPressed: () {
                      Navigator.popUntil(context, (route) => route.isFirst);
                    },
                    child: Text(
                      "Back to Home",
                      style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold),
                    ),
                  ),
                ),
              ],
            ),
          ),
        ),
      ),
    );
  }
}
