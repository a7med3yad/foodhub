import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'package:intl/intl.dart';
import '../providers/app_provider.dart';

class AdminDashboardScreen extends StatelessWidget {
  const AdminDashboardScreen({super.key});

  @override
  Widget build(BuildContext context) {
    return Consumer<AppProvider>(
      builder: (context, provider, child) {
        final orders = provider.orders;
        final totalOrders = orders.length;
        final totalRevenue = orders.fold(0.0, (sum, order) => sum + order.total);
        final pendingOrders = orders.where((o) => o.status == 'preparing').length;

        return Scaffold(
          appBar: AppBar(
            titleSpacing: 0,
            title: Padding(
              padding: const EdgeInsets.only(left: 6.0),
              child: Row(
                children: [
                  const Text(
                    "Food",
                    style: TextStyle(
                      fontSize: 22,
                      fontWeight: FontWeight.bold,
                      color: Color(0xFF111827),
                    ),
                  ),
                  Stack(
                    children: [
                      const Padding(
                        padding: EdgeInsets.only(left: 4),
                        child: Text(
                          "Hub",
                          style: TextStyle(
                            fontSize: 22,
                            fontWeight: FontWeight.bold,
                            color: Color(0xFF111827),
                          ),
                        ),
                      ),
                      Positioned(
                        left: 4,
                        right: 0,
                        bottom: -2,
                        child: Container(
                          height: 3,
                          decoration: BoxDecoration(
                            color: Color(0xFFF97316),
                            borderRadius: BorderRadius.circular(4),
                          ),
                        ),
                      ),
                    ],
                  ),
                ],
              ),
            ),
            actions: [
              PopupMenuButton<String>(
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(10)),
                onSelected: (value) {
                  if (value == 'logout') {
                    provider.logout();
                    ScaffoldMessenger.of(context).showSnackBar(
                      const SnackBar(
                        content: Text('Logged out successfully'),
                        backgroundColor: Colors.green,
                      ),
                    );
                  }
                },
                itemBuilder: (context) => const [
                  PopupMenuItem(
                    value: 'logout',
                    child: Text('Logout'),
                  ),
                ],
                child: Padding(
                  padding: const EdgeInsets.symmetric(horizontal: 12),
                  child: Row(
                    children: [
                      Text(
                        provider.currentUser?.name ?? 'Admin',
                        style: const TextStyle(fontSize: 14),
                      ),
                      const SizedBox(width: 4),
                      const Icon(Icons.arrow_drop_down),
                    ],
                  ),
                ),
              ),
            ],
          ),

          body: SingleChildScrollView(
            padding: const EdgeInsets.all(16),
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                /// ---- STATS CARDS ----
                Column(
                  children: [
                    _StatCard(
                      label: 'Total Orders',
                      value: totalOrders.toString(),
                      icon: Icons.shopping_bag,
                    ),
                    _StatCard(
                      label: 'Total Revenue',
                      value: '\$${totalRevenue.toStringAsFixed(2)}',
                      icon: Icons.attach_money,
                    ),
                    _StatCard(
                      label: 'Pending Orders',
                      value: pendingOrders.toString(),
                      icon: Icons.pending,
                    ),
                  ],
                ),

                const SizedBox(height: 32),

                const Text(
                  'Recent Orders',
                  style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
                ),
                const SizedBox(height: 16),

                /// ---- ORDERS LIST ----
                ...orders.reversed.take(20).map((order) {
                  return Card(
                    margin: const EdgeInsets.only(bottom: 16),
                    child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Column(
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          /// TOP ROW (Order info + Status dropdown)
                          Row(
                            children: [
                              Expanded(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    Text(
                                      'Order #${order.id}',
                                      style: const TextStyle(
                                          fontSize: 18, fontWeight: FontWeight.bold),
                                    ),
                                    const SizedBox(height: 4),
                                    Text(order.restaurantName,
                                        style: const TextStyle(fontSize: 14)),
                                    const SizedBox(height: 4),
                                    Text(
                                      DateFormat('MMM dd, yyyy HH:mm')
                                          .format(order.createdAt),
                                      style: const TextStyle(
                                          fontSize: 12, color: Colors.grey),
                                    ),
                                  ],
                                ),
                              ),

                              /// FIXED DROPDOWN NO OVERFLOW
                              DropdownButton<String>(
                                value: order.status,
                                borderRadius: BorderRadius.circular(8),
                                items: const [
                                  DropdownMenuItem(
                                      value: 'preparing', child: Text('Preparing')),
                                  DropdownMenuItem(
                                      value: 'on-the-way', child: Text('On the Way')),
                                  DropdownMenuItem(
                                      value: 'delivered', child: Text('Delivered')),
                                ],
                                onChanged: (newStatus) {
                                  if (newStatus != null) {
                                    provider.updateOrderStatus(order.id, newStatus);
                                    ScaffoldMessenger.of(context).showSnackBar(
                                      SnackBar(
                                        content: Text(
                                            'Order ${order.id} updated to $newStatus'),
                                        backgroundColor: Colors.green,
                                      ),
                                    );
                                  }
                                },
                              ),
                            ],
                          ),

                          const SizedBox(height: 12),

                          /// ITEMS SECTION
                          Container(
                            padding: const EdgeInsets.all(12),
                            decoration: BoxDecoration(
                              color: const Color(0xFFF9FAFB),
                              borderRadius: BorderRadius.circular(8),
                            ),
                            child: Column(
                              children: order.items.map((item) {
                                return Row(
                                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                                  children: [
                                    Text('${item.quantity}x ${item.menuItem.name}',
                                        style: const TextStyle(fontSize: 14)),
                                    Text(
                                      '\$${(item.menuItem.price * item.quantity).toStringAsFixed(2)}',
                                      style: const TextStyle(fontSize: 14),
                                    ),
                                  ],
                                );
                              }).toList(),
                            ),
                          ),

                          const SizedBox(height: 12),

                          /// BOTTOM ROW (Address + Total)
                          Row(
                            children: [
                              Expanded(
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    if (order.phone != null)
                                      Text('Phone: ${order.phone}',
                                          style: const TextStyle(fontSize: 12)),
                                    if (order.address != null)
                                      Text(
                                        'Address: ${order.address}',
                                        style: const TextStyle(fontSize: 12),
                                        maxLines: 2,
                                        overflow: TextOverflow.ellipsis,
                                      ),
                                  ],
                                ),
                              ),
                              Text(
                                'Total: \$${order.total.toStringAsFixed(2)}',
                                style: const TextStyle(
                                    fontSize: 16, fontWeight: FontWeight.bold),
                              ),
                            ],
                          ),
                        ],
                      ),
                    ),
                  );
                }),
              ],
            ),
          ),
        );
      },
    );
  }
}

/// --------------------------------------------------
/// CLEAN RESPONSIVE STAT CARD
/// --------------------------------------------------
class _StatCard extends StatelessWidget {
  final String label;
  final String value;
  final IconData icon;

  const _StatCard({
    required this.label,
    required this.value,
    required this.icon,
  });

  @override
  Widget build(BuildContext context) {
    return Card(
      elevation: 1,
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Row(
              children: [
                Icon(icon, color: const Color(0xFFF97316)),
                const SizedBox(width: 8),
                Expanded(
                  child: Text(
                    label,
                    style: const TextStyle(fontSize: 12, color: Colors.grey),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 8),
            Text(
              value,
              style: const TextStyle(
                fontSize: 24,
                fontWeight: FontWeight.bold,
                color: Color(0xFFF97316),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
