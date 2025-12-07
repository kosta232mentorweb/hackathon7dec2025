#import "TapticPlugin.h"

@interface TapticPlugin ()
@property (nonatomic, strong) UINotificationFeedbackGenerator* notificationGenerator;
@property (nonatomic, strong) NSArray<UIImpactFeedbackGenerator*>* impactGenerators;
@property (nonatomic, strong) UISelectionFeedbackGenerator* selectionGenerator;
@end


@implementation TapticPlugin

static TapticPlugin * _instance;
+ (TapticPlugin*) instance {
	@synchronized(self){
		if(_instance == nil){
			_instance = [[self alloc] init];
		}
	}
	
	return _instance;
}

- (id) init {
	if(self = [super init]){
		self.notificationGenerator = [UINotificationFeedbackGenerator new];
		[self.notificationGenerator prepare];

		self.impactGenerators = @[
			[[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleLight],
			[[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleMedium],
			[[UIImpactFeedbackGenerator alloc] initWithStyle:UIImpactFeedbackStyleHeavy],
		];
		for(UIImpactFeedbackGenerator* impact in self.impactGenerators){
			[impact prepare];
		}

		self.selectionGenerator = [UISelectionFeedbackGenerator new];
		[self.selectionGenerator prepare];
	}

	return self;
}

- (void) dealloc {
	self.notificationGenerator = NULL;
	self.impactGenerators = NULL;
	self.selectionGenerator = NULL;
}

- (void) notification:(UINotificationFeedbackType)type{
	[self.notificationGenerator notificationOccurred:type];
}

- (void) impact:(UIImpactFeedbackStyle)style{
	[self.impactGenerators[(int) style] impactOccurred];
}

- (void) selection{
	[self.selectionGenerator selectionChanged];
}

+ (BOOL) isSupport{
	NSNumber* support = [[UIDevice currentDevice] valueForKey:@"_feedbackSupportLevel"];
	
	return support.intValue == 2;
}

@end



extern "C" {
	void TapticNotification(int type){
		[[TapticPlugin instance] notification:(UINotificationFeedbackType) type];
	}

	void TapticImpact(int style) {
		[[TapticPlugin instance] impact:(UIImpactFeedbackStyle) style];
	}

	void TapticSelection() {
		[[TapticPlugin instance] selection];
	}

	bool TapticIsSupport() {
		return [TapticPlugin isSupport];
	}
}
