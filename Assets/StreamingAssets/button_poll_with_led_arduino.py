import serial
import socket
import threading

# Serial configuration
SERIAL_PORT = '/dev/ttyUSB0'  # Change as needed
BAUD_RATE = 9600

# TCP configuration
TCP_HOST = '0.0.0.0'
TCP_PORT = 65432

def serial_to_socket(serial_conn, client_socket):
    """Reads from Arduino serial and sends to TCP client."""
    try:
        while True:
            data = serial_conn.readline()
            if data:
                print(f"[Serial → TCP] {data.decode(errors='ignore').strip()}")
                client_socket.sendall(data)
    except Exception as e:
        print(f"[Serial Read Error] {e}")
    finally:
        serial_conn.close()
        client_socket.close()

def socket_to_serial(client_socket, serial_conn):
    """Reads from TCP client and writes to Arduino serial."""
    try:
        while True:
            data = client_socket.recv(1024)
            if not data:
                break
            print(f"[TCP → Serial] {data}")
            serial_conn.write(data)
    except Exception as e:
        print(f"[Socket Read Error] {e}")
    finally:
        serial_conn.close()
        client_socket.close()

def handle_connection(serial_conn, client_socket):
    # Two threads for bidirectional communication
    threading.Thread(target=serial_to_socket, args=(serial_conn, client_socket), daemon=True).start()
    threading.Thread(target=socket_to_serial, args=(client_socket, serial_conn), daemon=True).start()

def start_server():
    try:
        ser = serial.Serial(SERIAL_PORT, BAUD_RATE, timeout=1)
        print(f"[Info] Connected to Arduino on {SERIAL_PORT} at {BAUD_RATE} baud.")
    except serial.SerialException as e:
        print(f"[Serial Error] {e}")
        return

    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as server_socket:
        server_socket.bind((TCP_HOST, TCP_PORT))
        server_socket.listen(1)
        print(f"[Info] TCP server listening on {TCP_HOST}:{TCP_PORT}...")

        while True:
            client_sock, addr = server_socket.accept()
            print(f"[Info] Client connected from {addr}")
            handle_connection(ser, client_sock)

if __name__ == "__main__":
    start_server()
