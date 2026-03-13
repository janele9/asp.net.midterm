block 3
If in the future we want an email to be sent automatically when a task is completed (when the ontaskcompleted event is triggered), I would choose the asynchronous method (via messages).

Why not synchronous?
If the mail server takes a long time to respond or crashes, the entire task completion operation will hang and wait, and the task must be completed quickly, even if the email is not sent.

Why asynchronous is better:
The task completes instantly, and the notification service can live separately, in another container, or even on another server. If the email service goes down, the task will still complete normally.

rabbitMQ is the most popular program for such messages in .net projects. In Task Service, we publish the event "task completed." A separate service (NotificationService) listens to this queue and sends an email via SendGrid or Mailkit.
A synchronous option (just posting to /send-email) would be easier to write, but I wouldn't use it in a real project.