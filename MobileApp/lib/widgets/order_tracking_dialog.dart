import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../models/models.dart';

class OrderTrackingDialog extends StatelessWidget {
  final Order order;

  const OrderTrackingDialog({super.key, required this.order});

  @override
  Widget build(BuildContext context) {
    final steps = [
      {'key': 'preparing', 'icon': Icons.restaurant, 'title': 'Preparing', 'description': 'Your food is being prepared'},
      {'key': 'on-the-way', 'icon': Icons.delivery_dining, 'title': 'On the Way', 'description': 'Your order is out for delivery'},
      {'key': 'delivered', 'icon': Icons.check_circle, 'title': 'Delivered', 'description': 'Enjoy your meal!'},
    ];

    final currentIndex = steps.indexWhere((s) => s['key'] == order.status);

    return Dialog(
      child: Container(
        constraints: const BoxConstraints(maxWidth: 600),
        child: SingleChildScrollView(
          child: Padding(
            padding: const EdgeInsets.all(24),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    const Text(
                      'Order Tracking',
                      style: TextStyle(
                        fontSize: 24,
                        fontWeight: FontWeight.bold,
                      ),
                    ),
                    IconButton(
                      icon: const Icon(Icons.close),
                      onPressed: () => Navigator.of(context).pop(),
                    ),
                  ],
                ),
                const SizedBox(height: 16),

                Text(
                  'Order #${order.id}',
                  style: const TextStyle(
                    fontSize: 20,
                    fontWeight: FontWeight.bold,
                    color: Color(0xFFF97316),
                  ),
                ),
                Text(
                  order.restaurantName,
                  style: const TextStyle(fontSize: 16),
                ),
                const SizedBox(height: 24),

                // Tracking Steps
                ...List.generate(steps.length, (index) {
                  final step = steps[index];
                  final isCompleted = index < currentIndex;
                  final isActive = index == currentIndex;

                  return Column(
                    children: [
                      Container(
                        padding: const EdgeInsets.all(16),
                        decoration: BoxDecoration(
                          color: isActive
                              ? const Color(0xFFFFF7ED)
                              : isCompleted
                              ? const Color(0xFFF0FDF4)
                              : Colors.grey[100],
                          borderRadius: BorderRadius.circular(12),
                          border: Border.all(
                            color: isActive
                                ? const Color(0xFFF97316)
                                : isCompleted
                                ? Colors.green
                                : Colors.grey[300]!,
                            width: 2,
                          ),
                        ),
                        child: Row(
                          children: [
                            Container(
                              width: 48,
                              height: 48,
                              decoration: BoxDecoration(
                                color: isActive
                                    ? const Color(0xFFF97316)
                                    : isCompleted
                                    ? Colors.green
                                    : Colors.white,
                                shape: BoxShape.circle,
                                border: Border.all(
                                  color: isActive
                                      ? const Color(0xFFF97316)
                                      : isCompleted
                                      ? Colors.green
                                      : Colors.grey[300]!,
                                  width: 2,
                                ),
                              ),
                              child: Icon(
                                step['icon'] as IconData,
                                color: isActive || isCompleted
                                    ? Colors.white
                                    : Colors.grey,
                              ),
                            ),
                            const SizedBox(width: 16),
                            Expanded(
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Text(
                                    step['title'] as String,
                                    style: const TextStyle(
                                      fontWeight: FontWeight.bold,
                                      fontSize: 16,
                                    ),
                                  ),
                                  const SizedBox(height: 4),
                                  Text(
                                    step['description'] as String,
                                    style: const TextStyle(
                                      fontSize: 14,
                                      color: Colors.grey,
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          ],
                        ),
                      ),
                      if (index < steps.length - 1)
                        Container(
                          width: 2,
                          height: 24,
                          margin: const EdgeInsets.symmetric(vertical: 4),
                          color: index < currentIndex
                              ? Colors.green
                              : Colors.grey[300],
                        ),
                    ],
                  );
                }),
                const SizedBox(height: 24),

                // Order Items
                Container(
                  padding: const EdgeInsets.all(16),
                  decoration: BoxDecoration(
                    color: Colors.grey[100],
                    borderRadius: BorderRadius.circular(8),
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Text(
                        'Order Items',
                        style: TextStyle(
                          fontSize: 18,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      const SizedBox(height: 12),
                      ...order.items.map((item) {
                        return Padding(
                          padding: const EdgeInsets.only(bottom: 8),
                          child: Row(
                            mainAxisAlignment: MainAxisAlignment.spaceBetween,
                            children: [
                              Expanded(
                                child: Text(
                                  '${item.quantity}x ${item.menuItem.name}',
                                ),
                              ),
                              Text(
                                '\$${(item.menuItem.price * item.quantity).toStringAsFixed(2)}',
                              ),
                            ],
                          ),
                        );
                      }),
                      const Divider(),
                      Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          const Text(
                            'Total',
                            style: TextStyle(
                              fontSize: 18,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                          Text(
                            '\$${order.total.toStringAsFixed(2)}',
                            style: const TextStyle(
                              fontSize: 18,
                              fontWeight: FontWeight.bold,
                            ),
                          ),
                        ],
                      ),
                    ],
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
