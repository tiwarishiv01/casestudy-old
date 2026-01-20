import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { environment } from '../../environments/environment';

interface ChatMessage {
  message: string;
  userId?: string;
}

interface ChatResponse {
  response: string;
  timestamp: string;
  context: string;
}

interface ChatHistory {
  type: 'user' | 'bot';
  message: string;
  timestamp: Date;
}

@Component({
  selector: 'app-chatbot',
  standalone: true,
  imports: [CommonModule, FormsModule, HttpClientModule],
  templateUrl: './chatbot.component.html',
  styleUrl: './chatbot.component.css'
})
export class ChatbotComponent implements OnInit {
  currentMessage: string = '';
  chatHistory: ChatHistory[] = [];
  isLoading: boolean = false;
  isMinimized: boolean = true;
  
  private apiUrl = environment.apiUrl; // Use environment API URL

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.addBotMessage("Hello! Welcome to our Hotel Management System. I'm here to help you with information about rooms, reservations, services, and more. How can I assist you today?");
  }

  toggleChatbot(): void {
    this.isMinimized = !this.isMinimized;
    if (!this.isMinimized && this.chatHistory.length === 1) {
      // Load initial info when first opened
      this.loadHotelInfo();
    }
  }

  sendMessage(): void {
    if (!this.currentMessage.trim() || this.isLoading) {
      return;
    }

    const userMessage = this.currentMessage.trim();
    this.addUserMessage(userMessage);
    this.currentMessage = '';
    this.isLoading = true;

    const chatRequest: ChatMessage = {
      message: userMessage,
      userId: this.getCurrentUserId()
    };

    this.http.post<ChatResponse>(`${this.apiUrl}/chatbot/chat`, chatRequest)
      .subscribe({
        next: (response) => {
          this.addBotMessage(response.response);
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error sending message:', error);
          this.addBotMessage("I apologize, but I'm experiencing technical difficulties. Please try again later or contact our staff for assistance.");
          this.isLoading = false;
        }
      });
  }

  loadHotelInfo(): void {
    this.http.get<any>(`${this.apiUrl}/chatbot/info`)
      .subscribe({
        next: (info) => {
          let infoMessage = `${info.message}\n\nI can help you with:\n`;
          info.availableTopics.forEach((topic: string, index: number) => {
            infoMessage += `${index + 1}. ${topic}\n`;
          });
          infoMessage += '\nFeel free to ask me anything about our hotel!';
          this.addBotMessage(infoMessage);
        },
        error: (error) => {
          console.error('Error loading hotel info:', error);
        }
      });
  }

  private addUserMessage(message: string): void {
    this.chatHistory.push({
      type: 'user',
      message: message,
      timestamp: new Date()
    });
    this.scrollToBottom();
  }

  private addBotMessage(message: string): void {
    this.chatHistory.push({
      type: 'bot',
      message: message,
      timestamp: new Date()
    });
    this.scrollToBottom();
  }

  private getCurrentUserId(): string | undefined {
    // You can implement user ID retrieval from your auth service
    // For now, returning undefined
    return undefined;
  }

  private scrollToBottom(): void {
    setTimeout(() => {
      const chatMessages = document.querySelector('.chat-messages');
      if (chatMessages) {
        chatMessages.scrollTop = chatMessages.scrollHeight;
      }
    }, 100);
  }

  onKeyPress(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.sendMessage();
    }
  }

  clearChat(): void {
    this.chatHistory = [];
    this.addBotMessage("Chat cleared! How can I help you today?");
  }

  formatMessage(message: string): string {
    return message.replace(/\n/g, '<br>');
  }
}
