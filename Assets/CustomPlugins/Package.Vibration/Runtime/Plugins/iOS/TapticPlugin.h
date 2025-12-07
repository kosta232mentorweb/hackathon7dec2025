#ifndef TapticPlugin_h
#define TapticPlugin_h

#import <UIKit/UIKit.h>

@interface TapticPlugin : NSObject {

}

+ (TapticPlugin*) instance;
- (void) notification:(UINotificationFeedbackType) type;
- (void) impact:(UIImpactFeedbackStyle) style;
- (void) selection;
+ (BOOL) isSupport;

@end

#endif